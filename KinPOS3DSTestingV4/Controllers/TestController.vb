Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Reflection
Imports System.Threading.Tasks
Imports System.Web.Http
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports NLog
Imports System.Text
Imports Microsoft.AspNetCore.Mvc
Imports System.Net.WebRequestMethods
Imports System.Web.Http.Results
Namespace ControllerTest
    Public Class TestController
        Inherits Controller
        Public Shared AccessToken As String ' Variable pública para el token
        Private Shared ReadOnly Logger As Logger = LogManager.GetCurrentClassLogger()
        Public Shared URL As String
        ' GET: Test2
        Function Pruebas3DS() As ActionResult
            Return View()
        End Function

        <Obsolete>
        Function HandleResponseChalenge() As ActionResult
            Return View()
        End Function

        <Obsolete>
        Public Function HandleResponseChallenge(responseObj As Object) As ActionResult
            ViewBag.Data = responseObj
            Return View()
        End Function

        Public Function ResponseThreeDs(responseObj As Object) As ActionResult
            Dim Pcoll As NameValueCollection = HttpContext.Request.Params

            If Not IsNothing(Pcoll.Get("cres")) And Not IsNothing(Pcoll.Get("threeDSSessionData")) Then
                ViewBag.ResAuth = New With {
                    .Status = "00",
                    .cres = Pcoll.Get("cres"),
                    .threeDSSessionData = Pcoll.Get("threeDSSessionData"),
                    .Message = "Se recibe respuesta del proceso OTP",
                    .Provider = "kinpos"
                }
            Else
                ViewBag.ResAuth = New With {
                   .Status = "06",
                   .Message = "No se recibe campos necesario para continuar con el proceso",
                   .Provider = "kinpos"
               }
            End If
            Return View()
        End Function



        <HttpPost>
        <Route("GetToken")>
        Public Async Function GetToken() As Threading.Tasks.Task(Of String)

            Dim jsonData As String = New System.IO.StreamReader(Request.InputStream).ReadToEnd()
            Dim requestData = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(jsonData)
            URL = Convert.ToString(requestData("urlInput"))
            Dim credential As String = Convert.ToString(requestData("jsonData"))

            Using httpClient As HttpClient = New HttpClient()
                ' Add HTTP headers
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.511")
                httpClient.DefaultRequestHeaders.Add("Accept", "*/*")
                httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br")
                httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive")

                Dim token As String = String.Empty

                Try
                    Logger.Debug("Procede a la autorizacion")

                    Dim content As HttpContent = New StringContent(credential, Encoding.UTF8, "application/json")
                    Dim response As HttpResponseMessage = Await httpClient.PostAsync(URL, content)
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()

                    If response.IsSuccessStatusCode Then

                        Dim Result As JObject = JObject.Parse(responseBody)
                        token = Result("access_token").ToString()
                        AccessToken = token ' Actualizar la variable pública
                    Else
                        ' Loguear información adicional en caso de error
                        Logger.Debug($"Respuesta fallida: {response.StatusCode}")
                        Logger.Debug($"Cuerpo de respuesta: {responseBody}")
                    End If

                    Return responseBody ' Retorna el cuerpo completo de la respuesta

                Catch ex As Exception
                    Logger.Debug($"Excepción capturada: {ex.ToString()}")
                End Try

            End Using
        End Function

        <Obsolete>
        <Route("MakeHttpPostRequestSale")>
        Public Async Function MakeHttpPostRequestSale() As Task(Of ActionResult)

            Dim jsonData As String = New System.IO.StreamReader(Request.InputStream).ReadToEnd()
            Dim requestData = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(jsonData)
            Dim Link As String = Convert.ToString(requestData("urlInput"))
            Dim Sale As String = Convert.ToString(requestData("jsonData"))
            Dim httpClient As HttpClient = New HttpClient()

            Try
                ' Add HTTP headers
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.511")
                httpClient.DefaultRequestHeaders.Add("Accept", "*/*")
                httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br")
                httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive")
                httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AccessToken)
                Dim content As HttpContent = New StringContent(Sale, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = Await httpClient.PostAsync(Link, content)

                ' Leer y procesar la respuesta
                If response.IsSuccessStatusCode Then
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()
                    Dim responseObj As ModelData.RespondeSale = DeserializeJson(Of ModelData.RespondeSale)(responseBody)
                    Logger.Debug($"Respuesta de la Venta: {responseBody}")
                    Return Json(New With {.Data = responseObj})
                    ' Aquí, puedes hacer algo con la respuesta
                Else
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()
                    Dim responseObj As Object = DeserializeJson(Of Object)(responseBody)
                    Logger.Error($"Response body: {responseBody}")
                End If


            Catch ex As Exception
                Return Nothing
                Logger.Error("Ocurrio un error en KinPOS Api -> Test2 -> MakeHttpPostRequest")
                Logger.Error(ex)
            End Try
        End Function



        <Route("MakeHttpPostRequestPay")>
        Public Async Function MakeHttpPostRequestPay() As Task(Of ActionResult)

            Dim jsonData As String = New System.IO.StreamReader(Request.InputStream).ReadToEnd()
            Dim requestData = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(jsonData)
            Dim Link As String = Convert.ToString(requestData("urlInput"))
            Dim Sale As String = Convert.ToString(requestData("jsonData"))
            Dim ProcessPayment As String = Convert.ToString(requestData("ProcessPayment"))
            Dim Ref3 As String = Convert.ToString(requestData("Ref3"))
            Dim cres As String = Convert.ToString(requestData("cres"))
            Dim threeDSSessionData As String = Convert.ToString(requestData("threeDSSessionData"))

            Dim httpClient As HttpClient = New HttpClient()

            Try
                ' Add HTTP headers
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.511")
                httpClient.DefaultRequestHeaders.Add("Accept", "*/*")
                httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br")
                httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive")

                Dim ReqPay As Models.Pay.RequestPay = DeserializeJson(Of Models.Pay.RequestPay)(Sale)

                ReqPay.PurchaseData.Ref_3 = Ref3
                ReqPay.PaymentType = ProcessPayment
                If ProcessPayment = "17" Then
                    ReqPay.ExtraField.Add("cres", cres)
                    ReqPay.ExtraField.Add("threeDSSessionData", threeDSSessionData)
                End If
                Dim ReqPaySale = JsonConvert.SerializeObject(ReqPay)

                httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AccessToken)
                Dim content As HttpContent = New StringContent(ReqPaySale, Encoding.UTF8, "application/json")
                Dim response As HttpResponseMessage = Await httpClient.PostAsync(Link, content)


                ' Leer y procesar la respuesta
                If response.IsSuccessStatusCode Then
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()
                    Dim responseObj As ModelData.RespondeSale = DeserializeJson(Of ModelData.RespondeSale)(responseBody)
                    Logger.Info("=================================")
                    Logger.Debug($"Respuesta de la Venta:")
                    Logger.Debug($"{responseBody}")
                    Logger.Info("=================================")
                    Return Json(New With {.Data = responseObj})
                    ' Aquí, puedes hacer algo con la respuesta
                Else
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync()
                    Dim responseObj As Object = DeserializeJson(Of Object)(responseBody)
                    Logger.Info("=================================")
                    Logger.Info("Respuesta de Error PAY")
                    Logger.Info("=================================")
                    Logger.Error($"Response body: {responseBody}")
                    Return Json(New With {.Data = Nothing})
                End If


            Catch ex As Exception
                Return Nothing
                Logger.Error("Ocurrio un error en KinPOS Api -> Test2 -> MakeHttpPostRequest")
                Logger.Error(ex)
            End Try
        End Function


        <Obsolete>
        <HttpPost>
        <Route("HandleResponseFingerPrint")>
        Public Async Function HandleResponseFingerPrint() As Threading.Tasks.Task(Of ActionResult)
            Dim httpClient As HttpClient = New HttpClient()
            ' Add HTTP headers
            httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.511")
            httpClient.DefaultRequestHeaders.Add("Accept", "*/*")
            httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br")
            httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive")
            Dim Pcoll As NameValueCollection = HttpContext.Request.Params

            Try
                httpClient.DefaultRequestHeaders.Authorization = New System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AccessToken) ' Token para acceder a  los endpoint de 3DS
                ' Inicia el proceso del FP
                If Not IsNothing(Pcoll.Get("threeDSMethodData")) Then

                    Logger.Debug("Entro al proceso del FingerPrint")
                    Dim threeDSMethodData = Pcoll.GetValues("threeDSMethodData")(0)
                    Logger.Debug("threeDSMethodData: " & threeDSMethodData)
                    Dim requestData As New ModelData.RequestDatatrheeDS With {
                                .threeDSData = threeDSMethodData,
                                .cres = Nothing,
                                .threeDSSessionData = Nothing
                        }

                    Dim jsonPayload As String = JsonConvert.SerializeObject(requestData)
                    Dim content As HttpContent = New StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    Logger.Debug($"requestData: {requestData}")
                    ' POST a la URL deseada
                    Logger.Debug($"Contenido que se envia al Post 3DS: {jsonPayload}")
                    Dim Link3DS = ExtractBaseUrl(URL)
                    Dim responseURL As HttpResponseMessage = Await httpClient.PostAsync($"{Link3DS}/interfaces/api/Pay/1/0/Process3DS", content)

                    If responseURL.IsSuccessStatusCode Then
                        Dim responseBody As String = Await responseURL.Content.ReadAsStringAsync()
                        Dim responseObj As Object = DeserializeJson(Of Object)(responseBody)
                        Logger.Debug($"Respuesta del FP: {responseObj}")
                        ViewBag.Data = responseObj
                        Logger.Info("POST a Process3DS fue exitoso - FP.")
                        Return View()
                    Else
                        Dim responseBody As String = Await responseURL.Content.ReadAsStringAsync()
                        Dim responseObj As Object = DeserializeJson(Of Object)(responseBody)
                        Logger.Error($"Response body: {responseBody}")
                        ViewBag.Data = responseObj
                        Try
                            Dim errorResponseObj = JsonConvert.DeserializeObject(Of ModelData.PayErrorResponse)(responseBody)
                            Logger.Error($"Error detallado: {errorResponseObj.ApiSecurity.Message1} - {errorResponseObj.ApiSecurity.Message2}")
                            ViewBag.Data = errorResponseObj
                        Catch ex As Exception
                            Logger.Error(ex)
                            ViewBag.Data = responseBody
                        End Try

                        Return RedirectToAction("HandleResponseFingerPrint", "Test")
                    End If
                    Return View()
                End If

                ''Proceso del Challenge
                If Not IsNothing(Pcoll.Get("cres")) AndAlso Not IsNothing(Pcoll.Get("threeDSSessionData")) Then
                    Logger.Debug("[KinPOS PAY] [Se inicia proceso de 3DS Challenge]")
                    Dim threeDSSessionData = Pcoll.GetValues("threeDSSessionData")(0)
                    Dim cres = Pcoll.GetValues("cres")(0)
                    Logger.Debug("cres: " & cres)
                    Logger.Debug("threeDSSessionData: " & threeDSSessionData)
                    Dim requestData As New ModelData.RequestDatatrheeDS With {
                        .threeDSData = Nothing,
                        .cres = cres,
                        .threeDSSessionData = threeDSSessionData
                        }

                    Dim jsonPayload As String = JsonConvert.SerializeObject(requestData)
                    Dim content As HttpContent = New StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    Dim Link3DS = ExtractBaseUrl(URL)
                    Dim responseURL As HttpResponseMessage = Await httpClient.PostAsync($"{Link3DS}/interfaces/api/Pay/1/0/Process3DS", content)

                    If responseURL.IsSuccessStatusCode Then
                        Dim responseBody As String = Await responseURL.Content.ReadAsStringAsync()
                        Dim responseObj As Object = DeserializeJson(Of Object)(responseBody)
                        Logger.Debug($"Respuesta del challenge: {responseObj}")
                        HandleResponseChallenge(responseObj)
                    Else
                        Dim responseBody As String = Await responseURL.Content.ReadAsStringAsync()
                        Dim responseObj As Object = DeserializeJson(Of Object)(responseBody)
                        Logger.Error("Falló el POST a Process3DS - Challenge. Respuesta: " & responseBody)
                        Try
                            Dim errorResponseObj = JsonConvert.DeserializeObject(Of Object)(responseBody)

                            Logger.Error($"Error detallado: {errorResponseObj.ApiSecurity.Message1} - {errorResponseObj.ApiSecurity.Message2}")
                            HandleResponseChallenge(errorResponseObj)
                        Catch ex As Exception
                            Logger.Error(ex)
                        End Try
                        HandleResponseChallenge(responseObj)
                    End If


                End If

                Return View()

            Catch ex As Exception
                Logger.Error("Ocurrió un error en HandleSaleResponse: " & ex.Message)
            End Try

        End Function

        Public Function DeserializeJson(Of T)(jsonString As Object) As T
            Return JsonConvert.DeserializeObject(Of T)(jsonString)
        End Function
        Public Function ExtractBaseUrl(fullUrl As String) As String
            ' Encuentra la posición de la última ocurrencia de "/Interfaces"
            Dim index As Integer = fullUrl.LastIndexOf("/Interfaces")

            ' Si no se encuentra la cadena "/Interfaces", devuelve la URL completa
            If index = -1 Then
                Return fullUrl
            End If

            ' Extrae la subcadena hasta justo antes de "/Interfaces"
            Dim baseUrl As String = fullUrl.Substring(0, index)

            Return baseUrl
        End Function


    End Class
End Namespace