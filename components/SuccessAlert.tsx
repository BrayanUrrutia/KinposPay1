interface SuccessAlertProps {
  message: string
}

export function SuccessAlert({ message }: SuccessAlertProps) {
  return (
    <div className="mb-4 p-4 bg-green-50 border border-green-200 rounded-lg">
      <p className="text-green-800 font-semibold">Success</p>
      <p className="text-green-700 text-sm mt-1">{message}</p>
    </div>
  )
}
