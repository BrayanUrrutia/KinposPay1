import type { Metadata } from 'next'
import './globals.css'

export const metadata: Metadata = {
  title: 'KinPOS Pay - Payment Gateway',
  description: '3DS Secure Payment Processing with KinPOS',
}

export const viewport = {
  themeColor: '#3b82f6',
  userScalable: false,
}

export default function RootLayout({
  children,
}: {
  children: React.ReactNode
}) {
  return (
    <html lang="en" className="bg-background">
      <body className="text-foreground">
        {children}
      </body>
    </html>
  )
}
