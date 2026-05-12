
Namespace Models.Pay
    Public Class Tax
        Public Property Name As String
        Public Property Amount As String
        Public Property IsIncluded As String
        Public Property Id As String
        Public Property TaxAlias As String
    End Class

    Public Class PurchaseData
        Public Property Terminal_Id As String
        Public Property Merchant_Id As String
        Public Property Amount As String
        Public Property Taxes As Tax()
        Public Property Description As String
        Public Property Ref_1 As String
        Public Property Ref_2 As String
        Public Property Ref_3 As String
        Public Property Currency_code As String
        Public Property Request_Date As String
    End Class

    Public Class UserInformation
        Public Property Payer_id As String
        Public Property Payer_firstname As String
        Public Property Payer_lastname As String
        Public Property Payer_mobile As String
        Public Property Payer_phone As String
        Public Property Payer_email As String
        Public Property Payer_region As String
        Public Property Payer_city As String
        Public Property Payer_address As String
        Public Property Payer_country As String
        Public Property Payer_zip As String
        Public Property Payer_ip As String
    End Class

    Public Class ApiSecurity
        Public Property Message_signature As String
        Public Property UserName As String
    End Class

    Public Class ExtraFile
        Public Property Name As String
        Public Property Value As String
    End Class

    Public Class RequestPay
        Public Property PurchaseData As PurchaseData
        Public Property UserInformation As UserInformation
        Public Property ApiSecurity As ApiSecurity
        Public Property ExtraField As Dictionary(Of String, Object)
        Public Property ResponseUrl As String
        Public Property EncryptedCardData As String
        Public Property Typerequest As String
        Public Property PaymentType As Integer
    End Class



End Namespace
