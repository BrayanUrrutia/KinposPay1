Imports System.ComponentModel.DataAnnotations

Public Class ModelData

    Public Class RequestDatatrheeDS
        Public Property threeDSData As String
        Public Property cres As String
        Public Property threeDSSessionData As String
    End Class
    Public Class ResponseApiSecurity
        ''' <summary>
        ''' Firma de la respuesta
        ''' </summary>
        ''' <returns></returns>
        Property Message_signature As String
        ''' <summary>
        ''' Usuario de Kinpos api
        ''' </summary>
        ''' <returns></returns>
        Property UserName As String
    End Class
    Public Class ResponsePurchaseData
        ''' <summary>
        ''' Terminal Id del comercio
        ''' </summary>
        ''' <returns></returns>
        <Required,
         MaxLength(15)>
        Property Terminal_Id As String

        ''' <summary>
        ''' Merchant Id Del comercio
        ''' </summary>
        ''' <returns></returns>
        <Required,
         MaxLength(15)>
        Property Merchant_Id As String
        ''' <summary>
        ''' Monto que se proceso en la transaccion
        ''' </summary>
        ''' <returns></returns>
        Property Amount As String
        ''' <summary>
        ''' Impusto que se procesaron en la transaccion
        ''' </summary>
        ''' <returns></returns>
        Property Taxes As List(Of Tax)
        ''' <summary>
        ''' 
        ''' </summary>
        ''' <returns></returns>
        Property Description As String
        ''' <summary>
        ''' Referencia generada del pago (RRN)
        ''' </summary>
        ''' <returns></returns>
        Property Ref_1 As String
        ''' <summary>
        ''' Referencia generada del pago (IntRef)
        ''' </summary>
        ''' <returns></returns>
        Property Ref_2 As String
        ''' <summary>
        ''' Referencia generada del pago (orderId)
        ''' </summary>
        ''' <returns></returns>
        Property Ref_3 As String
        Property Ref_4 As String
        ''' <summary>
        ''' Codigo de la moneda
        ''' </summary>
        ''' <returns></returns>
        Property Currency_code As String
        ''' <summary>
        ''' Fecha en la que se respondio la transaccion
        ''' </summary>
        ''' <returns></returns>
        Property Request_Date As String
        Property ReferenceNumber As String
    End Class
    Public Class Tax
        ''' <summary>
        ''' Nombre del impuesto
        ''' </summary>
        ''' <returns></returns>
        <MaxLength(20)>
        Property Name As String
        ''' <summary>
        ''' Monto del impuesto.
        ''' Por defecto los dos ultimo digitos se toman como decimal Ejemplo:
        ''' 1000 equivale a 10.00
        ''' 10 equivale a 00.10
        ''' 20000 equivale a 20.00
        ''' </summary>
        ''' <returns></returns>
        <MaxLength(20)>
        Property Amount As String
        ''' <summary>
        ''' Indica si el monto del impuesto se suma en la pasarela
        ''' True si el monto del impuesto de suma en el monto del pago. False si el monto no se suma 
        ''' </summary>
        ''' <returns></returns>
        Property IsIncluded As String
        ''' <summary>
        ''' Valor que se retona del impuesto
        ''' </summary>
        ''' <returns></returns>
        Property ReturnBase As String
    End Class
    Public Class RespondeSale
        Property Status As String

        ''' <summary>
        ''' Datos de seguridad de la aplicación
        ''' </summary>
        ''' <returns></returns>
        Property ApiSecurity As ResponseApiSecurity

        Property PaymentData As ResponsePurchaseData

        ''' <summary>
        ''' Fecha y Hora de la respuesta representado en un string (Formato ddMMyyyyHHmmss Ejemplo 15072019170520)
        ''' </summary>
        ''' <returns></returns>
        Property Responsedate As String


        ''' <summary>
        ''' Código de respuesta de la transacción
        ''' </summary>
        ''' <returns></returns>
        Property ResponseCode As String

        ''' <summary>
        ''' Descripción de la respuesta recibida
        ''' </summary>
        ''' <returns></returns>
        Property ResponseMessage As String
        ''' <summary>
        ''' Código de autorización de la transacción
        ''' </summary>
        ''' <returns></returns>
        Property AuthorizationCode As String

        ''' <summary>
        ''' URL donde se va a devolver la respuesta de la transacción de KinPOS PAY
        ''' </summary>
        ''' <returns></returns>
        Property ResponseUrl As String

        Property ExtraFile As ExtraFileList
    End Class
    Public Class ExtraFileList
        Property threeDSMethodURL As String
        Property threeDSMethodData As String
        Property creq As String
        Property action As String
        Property ActionUrl As String
        Property threeDSSessionData As String
        Property TTId As String
    End Class
    Public Class ReqFingerPrint
        Property Creq As String
        Property Action As String
        Property ThreeDSSessionData As String
        Property ResponseCode As String
        Property ResponseMessage As String
        Property CardholderInfo As String
        Property dsTransID As String
        Property eci As String
        Property ResponseFingerPrint As String
    End Class
    Public Class PayResponse
        Property Status As String
        Property ResponseCode As String
        Property ResponseUrl As String
        Property ResponseUrl_3ds As String
        Property TypeRequest As String
        Property PaymentInformation As PaymentInformation
        Property ApiSecurity As ApiSecurity
        Property ExtraFile As Object
        Property ResponseDate As String
        Property ResponseMessage As String
        Property ResponseDescription As String

    End Class
    Public Class JsonAuthenticationCredentials
        ''' <summary>
        ''' Nombre de usuario
        ''' </summary>
        ''' <returns></returns>
        Public Property username As String
        ''' <summary>
        ''' Contraseña
        ''' </summary>
        ''' <returns></returns>
        Public Property password As String
    End Class
    Public Class PaymentInformation
        Property Ref1 As String
        Property Ref2 As String
        Property ReferenceNumber As String
        Property AveragePurchase As String
        Property Merchant_Id As String
        Property Amount As String
        Property Terminal_Id As String
        Property Currency_code As String
        Property Description As String
        Property AuthorizationCode As String
    End Class
    Public Class ApiSecurity
        Property Responsedate As String
        Property Message_signature As String
        Property Message1 As String
        Property Message2 As String
    End Class
    Public Class PayErrorResponse
        Public Property ApiSecurity As Object
    End Class
End Class
