export function Header() {
  return (
    <header className="border-b border-gray-200 bg-white shadow-sm">
      <div className="container mx-auto px-4 py-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold text-primary">KinPOS Pay</h1>
            <p className="text-gray-600 text-sm mt-1">Secure 3DS Payment Gateway</p>
          </div>
          <div className="text-right text-sm text-gray-500">
            <p>Version 2.0</p>
            <p>Next.js Edition</p>
          </div>
        </div>
      </div>
    </header>
  )
}
