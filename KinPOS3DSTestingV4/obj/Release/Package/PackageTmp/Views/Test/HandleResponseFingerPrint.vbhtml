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
<title>Respuesta de 3DS FP</title>
<h2>Response Finger Print</h2>
<div id="FormDynamic">
</div>

<div id="Result">

</div>
<script>

       var res = @Html.Raw(jsonData);
console.log(res);
debugger
// Validate if 'Creq', 'Action', and 'ThreeDSSessionData' exist and are not null or undefined
if (res && 'Creq' in res && 'Action' in res && 'ThreeDSSessionData' in res) {
    if (res.Creq !== null && res.Creq !== undefined &&
        res.Action !== null && res.Action !== undefined &&
        res.ThreeDSSessionData !== null && res.ThreeDSSessionData !== undefined) {
            debugger
        DynamicFormRedirect3dsChallenge(res);
    } else {
        console.log(res.ResponseFingerPrint)
    }
} else {
    
    let obj = JSON.stringify(res.ResponseFingerPrint);
    $("#Result").append(`
                        <div class="mensaje-error" style="margin: 20px 0; padding: 15px; background-color: #ffdddd; border-left: 6px solid #f44336; color: #333;">
                            <p style="margin: 5px 0; line-height: 1.5; font-size: 16px;">Transacción Exitosa</p>
                            <p style="margin: 5px 0; line-height: 1.5; font-size: 16px;">Respuesta: ${obj}</p>
                        </div>
                        `)
    console.log(res.ResponseFingerPrint)
}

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