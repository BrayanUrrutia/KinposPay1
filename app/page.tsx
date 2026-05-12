import { PaymentForm } from '@/components/PaymentForm'
import { Header } from '@/components/Header'

export default function Home() {
  return (
    <main className="min-h-screen bg-gradient-to-br from-blue-50 to-indigo-50">
      <Header />
      <div className="container mx-auto px-4 py-12">
        <div className="max-w-2xl mx-auto">
          <PaymentForm />
        </div>
      </div>
    </main>
  )
}
