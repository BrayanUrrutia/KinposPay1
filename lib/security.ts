import crypto from 'crypto'

/**
 * Generates a message signature for KinPOS API requests
 * @param message The message to sign
 * @returns The SHA256 hash of the message
 */
export function generateMessageSignature(message: string): string {
  return crypto
    .createHash('sha256')
    .update(message)
    .digest('hex')
}

/**
 * Validates a message signature from KinPOS API response
 * @param message The original message
 * @param signature The signature to validate
 * @returns True if the signature is valid
 */
export function validateMessageSignature(message: string, signature: string): boolean {
  const expectedSignature = generateMessageSignature(message)
  return expectedSignature === signature
}

/**
 * Encrypts sensitive data using AES-256
 * @param data The data to encrypt
 * @param key The encryption key
 * @returns The encrypted data in hex format
 */
export function encryptData(data: string, key: string): string {
  const cipher = crypto.createCipher('aes-256-cbc', key)
  let encrypted = cipher.update(data, 'utf8', 'hex')
  encrypted += cipher.final('hex')
  return encrypted
}

/**
 * Decrypts data encrypted with encryptData
 * @param encrypted The encrypted data in hex format
 * @param key The decryption key
 * @returns The decrypted data
 */
export function decryptData(encrypted: string, key: string): string {
  const decipher = crypto.createDecipher('aes-256-cbc', key)
  let decrypted = decipher.update(encrypted, 'hex', 'utf8')
  decrypted += decipher.final('utf8')
  return decrypted
}
