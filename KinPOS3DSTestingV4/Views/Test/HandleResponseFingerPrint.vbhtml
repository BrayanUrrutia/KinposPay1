@Code
    ViewData("Title") = "HandleResponseFingerPrint"
    Layout = Nothing
    Dim jsonData As String = If(ViewBag.Data IsNot Nothing, Newtonsoft.Json.JsonConvert.SerializeObject(ViewBag.Data), "null")
End Code
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<style>
    #goBackButton {
        display: block;
        width: 200px;
        margin: 20px auto;
        padding: 10px 15px;
        font-size: 18px;
        color: #fff;
        background-color: #007bff;
        border: none;
        border-radius: 5px;
        cursor: pointer;
        box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
        transition: background-color 0.3s ease;
    }

        #goBackButton:hover {
            background-color: #0056b3;
        }
    #result {
        margin-top: 30px;
        padding: 20px;
        background-color: #fff;
        border: 1px solid #ddd;
        border-left: 5px solid #007bff;
        border-radius: 5px;
        box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
        color: #333;
        text-align: left;
        font-size: 16px;
        overflow: auto; /* Añade desplazamiento si el contenido es demasiado ancho */
        word-wrap: break-word; /* Asegura que las palabras largas no desborden el contenedor */
        max-width: 100%; /* Ajusta el ancho máximo al de su contenedor padre */
    }

    .result-container {
        margin: 30px auto;
        padding: 20px;
        background-color: #f9f9f9;
        border-radius: 8px;
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        color: #333;
        text-align: left;
        font-size: 16px;
        max-width: 600px; /* Limita el ancho para mejorar la legibilidad */
    }

        .result-container .mensaje-error {
            padding: 10px;
            background-color: #ffdddd;
            border-left: 6px solid #f44336;
            color: #333;
            margin-bottom: 10px;
        }

        .result-container pre {
            background-color: #e0e0e0;
            border-radius: 4px;
            padding: 10px;
            overflow-x: auto; /* Permite el desplazamiento horizontal si el contenido es muy ancho */
        }

        /* Añade estilos para los elementos <p> dentro de .result-container si es necesario */
        .result-container p {
            margin: 10px 0;
        }

        /* Añade estilos para los elementos <span> dentro de .result-container si es necesario */
        .result-container span {
            font-weight: bold;
        }

    .result-container {
        transition: opacity 0.3s ease-in-out;
    }

    .titulo {
        color: #333;
        text-align: center;
        font-size: 24px;
        margin-bottom: 20px;
    }


</style>
<title>Respuesta de 3DS</title>
<h2>Respuesta proceso 3DS</h2>
<div id="FormDynamic">
</div>

<div id="Result">

</div>
<script>

    let parsedRes = @Html.Raw(jsonData);
    console.log(resparsedRes)

   
    try {
        parsedRes = JSON.parse(resString);
    } catch (e) {
        console.error("Error al parsear 'res':", e);
        // Manejo del error, por ejemplo, puedes imprimir el error o el contenido de 'res' para depuración.
        console.log(resString);
        return; // Ahora 'return' es válido porque está dentro de una función.
    }

    // Ahora 'parsedRes' es un objeto, y puedes proceder con la validación.
    if ('Creq' in parsedRes && 'Action' in parsedRes && 'ThreeDSSessionData' in parsedRes) {
        if (parsedRes.Creq !== null && parsedRes.Creq !== undefined &&
            parsedRes.Action !== null && parsedRes.Action !== undefined &&
            parsedRes.ThreeDSSessionData !== null && parsedRes.ThreeDSSessionData !== undefined) {
            debugger;
            DynamicFormRedirect3dsChallenge(parsedRes);
        } else {
            // Verifica si 'ResponseFingerPrint' existe en 'parsedRes'.
            if ('ResponseFingerPrint' in parsedRes) {
                console.log(parsedRes.ResponseFingerPrint);
            } else {
                // Si no existe 'ResponseFingerPrint', imprimir el objeto entero.
                console.log(parsedRes);
            }
        }
    } else {
        // Si no existen las propiedades requeridas, imprimir el objeto entero.
        console.log(parsedRes);
    }

    $("#Result").append(`
                        <div class="mensaje-error" style="margin: 20px 0; padding: 15px; background-color: #ffdddd; border-left: 6px solid #f44336; color: #333;">
                            <p style="margin: 5px 0; line-height: 1.5; font-size: 16px;"></p>
                            <p style="margin: 5px 0; line-height: 1.5; font-size: 16px;">Respuesta: ${parsedRes}</p>
                        </div>
                        `)
// Redirection for 3ds challenge
    async function DynamicFormRedirect3dsChallenge(objForm) {
        console.log(objForm)
        console.log("entro en el porceso del redirect challenge")
    debugger
    let Form = `<form id="FrmRedirect" method="post" action="${objForm.Action}">
                  <input name="creq"  type="hidden" value="${objForm.Creq}"   >
                  <input name="threeDSSessionData"  type="hidden" value="${objForm.ThreeDSSessionData}"   >
                </form>`;

    $("#FormDynamic").append(Form);
    $("#FrmRedirect").submit();
}

  

</script>