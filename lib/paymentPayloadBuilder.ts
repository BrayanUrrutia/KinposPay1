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

export function buildRequestPayload(formData: FormData) {
  const currentDate = new Date()
  const requestDate = formatDateForKinPos(currentDate)

  const purchaseData = {
    Terminal_Id: formData.terminalId,
    Merchant_Id: formData.merchantId,
    Amount: convertAmountToKinPosFormat(formData.amount),
    Taxes: [],
    Description: formData.description,
    Ref_1: formData.ref1 || generateRef(),
    Ref_2: formData.ref2 || generateRef(),
    Ref_3: formData.ref3 || generateOrderId(),
    Currency_code: formData.currency,
    Request_Date: requestDate
  }

  const userInformation = {
    Payer_firstname: formData.payerFirstName,
    Payer_lastname: formData.payerLastName,
    Payer_email: formData.payerEmail,
    Payer_phone: formData.payerPhone,
    Payer_address: formData.payerAddress,
    Payer_city: formData.payerCity,
    Payer_zip: formData.payerZip,
    Payer_country: formData.payerCountry,
    Payer_region: formData.payerCity,
    Payer_ip: '127.0.0.1', // Will be replaced by server IP
    Payer_mobile: formData.payerPhone,
    Payer_id: generatePayerId()
  }

  const signature = generateMessageSignature(
    `${formData.username}${requestDate}${convertAmountToKinPosFormat(formData.amount)}`
  )

  const apiSecurity = {
    Message_signature: signature,
    UserName: formData.username
  }

  return {
    PurchaseData: purchaseData,
    UserInformation: userInformation,
    ApiSecurity: apiSecurity,
    ExtraField: {},
    ResponseUrl: `${process.env.NEXT_PUBLIC_APP_URL || 'http://localhost:3000'}/api/payment/response`,
    Typerequest: '1',
    PaymentType: 1
  }
}

function formatDateForKinPos(date: Date): string {
  const year = date.getFullYear().toString().slice(-2)
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  const seconds = String(date.getSeconds()).padStart(2, '0')
  
  return `${day}${month}${year}${hours}${minutes}${seconds}`
}

function convertAmountToKinPosFormat(amount: string): string {
  const numAmount = parseFloat(amount)
  return Math.round(numAmount * 100).toString()
}

function generateRef(): string {
  return Math.random().toString(36).substring(2, 15) + Math.random().toString(36).substring(2, 15)
}

function generateOrderId(): string {
  return `ORD-${Date.now()}-${Math.random().toString(36).substring(7)}`
}

function generatePayerId(): string {
  return `PAYER-${Math.random().toString(36).substring(2, 15)}`
}
