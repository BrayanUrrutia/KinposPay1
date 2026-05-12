interface ErrorAlertProps {
  message: string
}

export function ErrorAlert({ message }: ErrorAlertProps) {
  return (
    <div className="mb-4 p-4 bg-red-50 border border-red-200 rounded-lg">
      <p className="text-red-800 font-semibold">Error</p>
      <p className="text-red-700 text-sm mt-1">{message}</p>
    </div>
  )
}
