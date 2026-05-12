import axios from 'axios'
import { buildRequestPayload } from './paymentPayloadBuilder'
import { generateMessageSignature } from './security'

interface FormData {
  apiUrl: string
  username: string
  password: string
  merchantId: string
  terminalId: string
  amount: string
  currency: string
  description: string
  payerFirstName: string
  payerLastName: string
  payerEmail: string
  payerPhone: string
  payerAddress: string
  payerCity: string
  payerZip: string
  payerCountry: string
  ref1: string
  ref2: string
  ref3: string
}

interface PaymentResponse {
  success: boolean
  reference?: string
  error?: string
  data?: any
}

export async function ProcessPayment(formData: FormData): Promise<PaymentResponse> {
  try {
    // Step 1: Get Authentication Token
    console.log('[v0] Getting authentication token...')
    const tokenResponse = await getAuthToken(formData)
    
    if (!tokenResponse.access_token) {
      return {
        success: false,
        error: 'Failed to obtain authentication token'
      }
    }

    const accessToken = tokenResponse.access_token
    console.log('[v0] Authentication token obtained successfully')

    // Step 2: Build Payment Request
    console.log('[v0] Building payment request payload...')
    const paymentPayload = buildRequestPayload(formData)
    console.log('[v0] Payment payload:', paymentPayload)

    // Step 3: Process Payment
    console.log('[v0] Sending payment request...')
    const paymentUrl = `${formData.apiUrl}/interfaces/api/Pay/1/0/ProcessPayment`
    
    const paymentResponse = await axios.post(paymentUrl, paymentPayload, {
      headers: {
        'Authorization': `Bearer ${accessToken}`,
        'Content-Type': 'application/json',
        'User-Agent': 'KinPOS-Next.js/2.0',
        'Accept': 'application/json'
      }
    })

    console.log('[v0] Payment response received:', paymentResponse.data)

    // Step 4: Handle Response
    if (paymentResponse.data.Status === '00') {
      return {
        success: true,
        reference: paymentResponse.data.PaymentData?.Ref_2 || 'Unknown',
        data: paymentResponse.data
      }
    } else {
      return {
        success: false,
        error: paymentResponse.data.ResponseMessage || 'Payment processing failed',
        data: paymentResponse.data
      }
    }
  } catch (error) {
    console.error('[v0] Payment processing error:', error)
    if (axios.isAxiosError(error)) {
      return {
        success: false,
        error: error.response?.data?.ResponseMessage || error.message
      }
    }
    return {
      success: false,
      error: error instanceof Error ? error.message : 'Unknown error occurred'
    }
  }
}

async function getAuthToken(formData: FormData): Promise<any> {
  try {
    const credentials = {
      username: formData.username,
      password: formData.password
    }

    console.log('[v0] Authenticating with KinPOS API...')
    const authUrl = `${formData.apiUrl}/interfaces/api/Security/1/0/Authenticate`
    
    const response = await axios.post(authUrl, credentials, {
      headers: {
        'Content-Type': 'application/json',
        'User-Agent': 'KinPOS-Next.js/2.0',
        'Accept': 'application/json'
      }
    })

    return response.data
  } catch (error) {
    console.error('[v0] Authentication error:', error)
    throw error
  }
}
