@Code
    ViewData("Title") = "Pruebas3DS"
    Layout = Nothing

End Code

<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

<html lang="es">
<head>
    <meta charset="UTF-8">
    <title>API 3DS</title>
    <style>
        body {
            font-family: Arial, sans-serif;
        }

        .titulo {
            color: #333;
            text-align: center;
            font-size: 24px;
            margin-bottom: 20px;
        }

        #makeRequestButton {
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
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
        }

            #makeRequestButton:hover {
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
    </style>
</head>
<body>
    <h2 class="titulo">Pruebas API 3DS</h2>
    <button id="makeRequestButton">Hacer solicitud</button>
    <div id="result" class="result-container">
    </div>
    <div id="FormDynamic">
    </div>
</body>

</html>
<script>
    $(document).ready(function () {
        $("#makeRequestButton").click(function () {
            SendTransaction();
        });
    });
    const SendTransaction = async function () {
        try {
            const ReqTransaction = await fetch("/Test/MakeHttpPostRequestSale", {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                mode: "cors", // no-cors, *cors, same-origin
                cache: "no-cache", // *default, no-cache, reload, force-cache, only-if-cached
                credentials: "same-origin", // include, *same-origin, omit
                referrerPolicy: "no-referrer",
            });

            debugger
/*            const res = await ReqTransaction.json();*/
            const responseBody = await ReqTransaction.text();
            console.log(responseBody);

            // Si necesitas los datos en formato JSON:
            const res = JSON.parse(responseBody);

            debugger
            if (res && res.Data && res.Data.ExtraFile) {
                const extraFile = res.Data.ExtraFile;

                // Validar si 'threeDSMethodURL' y 'threeDSMethodData' existen y no son nulos
                if ('threeDSMethodURL' in extraFile && 'threeDSMethodData' in extraFile) {
                    if (extraFile.threeDSMethodURL && extraFile.threeDSMethodData) {
                        if (await ValideteURL(extraFile)) {
                            DynamicFormRedirect3ds(extraFile);  // Proceso para fingerprint
                        } else {
                            CompleteFingerPrint(extraFile);  // Proceso para el challenge si el fingerprint de la URL no funciona
                        }
                    }
                }

                // Validar si 'creq', 'action' y 'threeDSSessionData' existen y no son nulos o undefined
                if ('creq' in extraFile && 'action' in extraFile && 'threeDSSessionData' in extraFile) {
                    if ((extraFile.creq !== null && extraFile.creq !== undefined) &&
                        (extraFile.action !== null && extraFile.action !== undefined) &&
                        (extraFile.threeDSSessionData !== null && extraFile.threeDSSessionData !== undefined)) {
                        DynamicFormRedirect3dsChallenge(extraFile);
                    }
                }
            }

            if (res.Data.ResponseCode === "RZ" && !res.Data.ExtraFile) {
                let obj = JSON.stringify(res);
                // Mostrar mensaje de transacción rechazada
                $("#result").append(`
                        <div>
                            <p><strong>Transacción rechazada</strong></p>
                            <p><strong>Código de Respuesta:</strong> ${res.Data.ResponseCode}</p>
                            <p><strong>Mensaje de Respuesta:</strong> ${res.Data.ResponseMessage}</p>
                            <p><strong>Respuesta Completa:</strong> ${obj}</p>
                            </div>

                        `)
                return;
            }


        } catch (error) {
            console.error('Error:', error);
        }
    };

    debugger
    //Redirection proceso de 3ds finger print
    async function DynamicFormRedirect3ds(objForm) {
        debugger

        //let Form = `<form id="FrmRedirect" method="post" action="${objForm.threeDSMethodURL}">
        //              <input name="threeDSMethodData"  type="hidden" value="${objForm.threeDSMethodData}"   >
        //            </form>`

        const Form = `<form id="FrmRedirect" name="threeDSMethodDataForm" method="post" action="${objForm.threeDSMethodURL}">
                          <input type="hidden" id="threeDSMethodData" name="threeDSMethodData" value="${objForm.threeDSMethodData}"/>
                       </form>`;


        //let Form = `<form id="FrmRedirect" method="post" action="${objForm.threeDSMethodURL}" enctype="application/x-www-form-urlencoded">
        //        <input name="threeDSMethodData" type="hidden" value="${objForm.threeDSMethodData}">
        //    </form>`

        $("#FormDynamic").append(Form)
        $("#FrmRedirect").submit();
    }


    //Redirection proceso de 3ds challenge
    async function DynamicFormRedirect3dsChallenge(objForm) {

        let Form = `<form id="FrmRedirect" method="post" action="${objForm.action}">
                      <input name="creq"  type="hidden" value="${objForm.creq}"   >
                      <input name="threeDSSessionData"  type="hidden" value="${objForm.threeDSSessionData}"   >
                    </form>`

        $("#FormDynamic").append(Form)
        $("#FrmRedirect").submit();

    }

    async function CompleteFingerPrint(objForm) {


        let _URL = "/Test/HandleResponseFingerPrint"
        let Form = `<form id="FrmRedirect" method="post" action="${_URL}">
                      <input name="threeDSMethodData"  type="hidden" value="${objForm.threeDSMethodData}"   >
                    </form>`

        $("#FormDynamic").append(Form)
        $("#FrmRedirect").submit();
    }

    async function ValideteURL(objData) {
        debugger
        let Result = true;
        try {
            const response = await fetch(objData.threeDSMethodURL, {
                method: "POST",
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `threeDSMethodData=${objData.threeDSMethodData}`
            });

            if (!response.ok) {
                throw new Error(`Failed with status: ${response.status}`);
            }

            const responseData = await response.text();  // or response.json() if expecting JSON
            console.log("Response:", responseData);

            if (!response.ok) {
                const message = `Ocurrio un error con la peticion ${response.status}`;
                Result = false
                throw new Error(message)
            }

        } catch (e) {
            console.log(e);
            Result = false
        }
        return Result
    }

</script>