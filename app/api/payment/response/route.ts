import { NextRequest, NextResponse } from 'next/server'

interface PaymentResponse {
  Status: string
  ResponseCode: string
  ResponseMessage: string
  PaymentData: {
    Terminal_Id: string
    Merchant_Id: string
    Amount: string
    Ref_1: string
    Ref_2: string
    Ref_3: string
    Currency_code: string
  }
  ApiSecurity: {
    Message_signature: string
    UserName: string
  }
  ExtraFile?: {
    threeDSMethodURL?: string
    threeDSMethodData?: string
    creq?: string
    action?: string
  }
}

/**
 * Handles payment responses from KinPOS API
 * This endpoint receives callbacks after payment processing
 */
export async function POST(request: NextRequest) {
  try {
    console.log('[v0] Payment response received from KinPOS')
    
    const body = await request.json() as PaymentResponse
    
    console.log('[v0] Response Status:', body.Status)
    console.log('[v0] Response Code:', body.ResponseCode)
    console.log('[v0] Payment Reference:', body.PaymentData?.Ref_2)

    // Validate response signature
    if (!body.ApiSecurity?.Message_signature) {
      console.warn('[v0] Missing signature in response')
    }

    // Handle different response types
    if (body.ExtraFile?.threeDSMethodURL) {
      // 3DS method challenge required
      console.log('[v0] 3DS challenge required')
      return NextResponse.json({
        status: 'pending_authentication',
        requiresChallenge: true,
        threeDSData: body.ExtraFile
      })
    }

    // Success response
    if (body.Status === '00') {
      console.log('[v0] Payment processed successfully')
      return NextResponse.json({
        status: 'success',
        reference: body.PaymentData.Ref_2,
        authCode: body.ApiSecurity?.UserName || 'N/A'
      })
    }

    // Error response
    console.error('[v0] Payment failed:', body.ResponseMessage)
    return NextResponse.json({
      status: 'failed',
      error: body.ResponseMessage,
      code: body.ResponseCode
    }, { status: 400 })

  } catch (error) {
    console.error('[v0] Error processing payment response:', error)
    return NextResponse.json({
      status: 'error',
      error: error instanceof Error ? error.message : 'Unknown error'
    }, { status: 500 })
  }
}

/**
 * GET endpoint for payment status checks
 */
export async function GET(request: NextRequest) {
  const searchParams = request.nextUrl.searchParams
  const reference = searchParams.get('reference')
  const merchantId = searchParams.get('merchantId')

  if (!reference || !merchantId) {
    return NextResponse.json({
      error: 'Missing required parameters: reference and merchantId'
    }, { status: 400 })
  }

  try {
    console.log('[v0] Payment status check for reference:', reference)
    
    // In a real implementation, you would query your database
    // to get the payment status based on the reference
    
    return NextResponse.json({
      status: 'pending',
      reference: reference,
      message: 'Payment status check - implement database lookup'
    })
  } catch (error) {
    console.error('[v0] Error checking payment status:', error)
    return NextResponse.json({
      error: 'Failed to check payment status'
    }, { status: 500 })
  }
}
