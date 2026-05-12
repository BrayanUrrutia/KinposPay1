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

        input[type="text"], textarea, select {
            width: 100%;
            padding: 10px;
            margin: 10px 0;
            border-radius: 5px;
            border: 1px solid #ccc;
            box-sizing: border-box; /* Asegura que padding no aumente el tamaño */
        }
        .modal {
    display: none;
    position: fixed;
    z-index: 1000;
    left: 0; top: 0; width: 100vw; height: 100vh;
    overflow: auto;
    background: rgba(0,0,0,0.4);
}

.modal-contenido {
    background: #fff;
    margin: 13% auto;
    padding: 40px 30px;
    border-radius: 8px;
    width: 340px;
    box-shadow: 0 8px 32px rgba(0,0,0,0.2);
    text-align: center;
    position: relative;
    min-height: 140px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
}

.spinner {
    border: 6px solid #f3f3f3;
    border-top: 6px solid #007bff;
    border-radius: 50%;
    width: 50px;
    height: 50px;
    animation: girar 1s linear infinite;
}

@@keyframes girar {
  0% { transform: rotate(0deg);}
  100% { transform: rotate(360deg);}
}

        /* Estilo para el fondo del modal (overlay) */
        #modalIframe.modal {
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            width: 100vw;
            height: 100vh;
            background: rgba(0,0,0,0.5); /* Oscurece el fondo */
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 9999;
        }

        /* Estilo para el contenido centrado */
        #modalIframe .modal-contenido-iframe {
            background: #fff; /* Fondo blanco */
            border-radius: 16px; /* Bordes redondeados */
            box-shadow: 0 4px 32px rgba(0,0,0,0.18); /* Sombra elegante */
            padding: 0;
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        /* El iframe ocupa todo el espacio disponible del modal interno */
        #challengeFrame iframe {
            display: block;
            border: none;
            border-radius: 12px;
        }


    </style>
</head>
<body>
    <div>
        <h2 class="titulo">Pruebas API 3DS</h2>
        <input type="text" id="urlInput" placeholder="Ingresa la URL aquí..." />
        <br>
        <textarea id="jsonInput" rows="10" cols="50" placeholder='Ingresa tu JSON aquí...'></textarea>
        <br>
        <select id="tipoPeticion">
            <option value="">Seleccione...</option>
            <option value="autorizacion">Autorización</option>
            <option value="venta">Venta</option>
        </select>
        <button id="makeRequestButton">Hacer solicitud</button>
        <div id="result" class="result-container"></div>
        <div id="FormDynamic"></div>
    </div>
    <div id="apiResponse" class="result-container" style="display:none;">
        <h3>Respuesta de la API:</h3>
        <pre id="responseContent"></pre>
    </div>

    <div id="miModal" class="modal" style="display:none;">
        <div class="modal-contenido">
            <div class="spinner"></div>
            <div style="margin-top: 20px; font-size: 18px;">Por favor, espera a que el proceso se complete...</div>
        </div>
    </div>

    <div id="modalIframe" class="modal" style="display:none;">
        <div class="modal-contenido-iframe" id="challengeFrame">
            <iframe id="challenge-threeDs" name="challenge-threeDs" height="800" width="800" style="border:none;"></iframe>
            <!-- No incluyo el botón cerrar si NO quieres que sea cerrable -->
        </div>
    </div>

</body>
</html>

<script>
    var ProcessType = {
        Sale: 1,
        ErrollmentThree3ds: 15,
        CustomerAuth: 16,
        ChallengeThresDs: 17
    }
    var ProcessPayment = ProcessType.Sale
    var Ref3 = '',
        cres = '',
        threeDSSessionData = "";

    // Mostrar el modal: solo por código
    function mostrarModal() {
        $("#miModal").show();
    }
    // Ocultar el modal: solo por código
    function ocultarModal() {
        $("#miModal").hide();

    }

    window.addEventListener("message", MessageCallback, false);

    $(document).ready(function () {

        $("#makeRequestButton").click(function () {
            mostrarModal()
            const urlInput = $("#urlInput").val();
            const jsonData = $("#jsonInput").val();
            const Peticion = $("#tipoPeticion").val();
            // Cambiar la URL según el tipo de petición seleccionada
            if (Peticion === 'autorizacion') {
                tipoPeticion = '/Test/GetToken';

            } else if (Peticion === 'venta') {
                tipoPeticion = '/Test/MakeHttpPostRequestSale';
            }
            if (urlInput && jsonData && tipoPeticion) {
                SendTransaction(urlInput, jsonData, tipoPeticion);
            } else {
                alert("Por favor, complete todos los campos.");
            }
        });
    });




    const SendTransaction = async function (urlInput, jsonData, tipoPeticion) { // Pasar los parámetros url, jsonData, tipoPeticion
        debugger;
        try {
            mostrarModal()
            // Ya no necesitas volver a obtener jsonData aquí, ya que ya lo recibes como argumento de la función
            const requestData = {
                jsonData: jsonData,
                urlInput: urlInput,
                ProcessPayment: ProcessPayment,
                Ref3: Ref3,
                cres: cres,
                threeDSSessionData: threeDSSessionData
            };

            const ReqTransaction = await fetch(tipoPeticion, {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                mode: "cors", // no-cors, *cors, same-origin
                cache: "no-cache", // *default, no-cache, reload, force-cache, only-if-cached
                credentials: "same-origin", // include, *same-origin, omit
                referrerPolicy: "no-referrer",
                body: JSON.stringify(requestData)
            });
            debugger;
            /*            const res = await ReqTransaction.json();*/
            const responseBody = await ReqTransaction.text();
            console.log(responseBody);

            // Si necesitas los datos en formato JSON:
            const res = JSON.parse(responseBody);
            let obj = JSON.stringify(res);

            debugger
            if (res && res.Data && res.Data.ExtraFile) {
                const extraFile = res.Data.ExtraFile;

                // Validar si 'threeDSMethodURL' y 'threeDSMethodData' existen y no son nulos
                if ('threeDSMethodURL' in extraFile && 'threeDSMethodData' in extraFile) {
                    if (extraFile.threeDSMethodURL && extraFile.threeDSMethodData) {

                        DynamicFormRedirect3ds(extraFile, 1);

                    } else {

                        if (extraFile.threeDSMethodURL) {

                            extraFile.threeDSMethodURL = decodeBase64UTF8(extraFile.threeDSMethodURL);

                            DynamicFormRedirect3ds(extraFile, 2);
                        }
                    }
                }

                // Validar si 'creq', 'action' y 'threeDSSessionData' existen y no son nulos o undefined
                if ('creq' in extraFile && 'action' in extraFile && 'threeDSSessionData' in extraFile) {
                    if ((extraFile.creq !== null && extraFile.creq !== undefined) &&
                        (extraFile.action !== null && extraFile.action !== undefined) &&
                        (extraFile.threeDSSessionData !== null && extraFile.threeDSSessionData !== undefined)) {
                        DynamicFormRedirect3dsChallenge(extraFile, 1);
                    }
                }


                if ('creq' in extraFile && 'ActionUrl' in extraFile && 'threeDSSessionData' in extraFile) {
                    if ((extraFile.creq !== null && extraFile.creq !== undefined) &&
                        (extraFile.ActionUrl !== null && extraFile.action !== undefined) &&
                        (extraFile.threeDSSessionData !== null && extraFile.threeDSSessionData !== undefined)) {
                        DynamicFormRedirect3dsChallenge(extraFile, 2);

                    }
                }
            }

           
            $("#result").append(`
                        <div class="mensaje-error" style="margin: 20px 0; padding: 15px; background-color: #ffdddd; border-left: 6px solid #f44336; color: #333;">
                            <p style="margin: 5px 0; line-height: 1.5; font-size: 16px;"></p>
                            <p style="margin: 5px 0; line-height: 1.5; font-size: 16px;">Respuesta: ${obj}</p>
                        </div>
                        `)
            ocultarModal();
            return;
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
            console.error("Error en la solicitud:", error);

        }
    };

    function onLoadHandler(e) {
        console.log('El contenido del iframe ha sido completamente cargado.');
        // Aquí puedes ejecutar cualquier código que necesite correr una vez que el iframe esté listo.
        ProcessPayment = ProcessType.CustomerAuth
        requestInProgress = false
        console.log('Enviar datos de la MakeHttpPostRequestPay 1');
        const jsonData1 = $("#jsonInput").val();
        const urlInput1 = $("#urlInput").val();

        SendTransaction(urlInput1, jsonData1, '/Test/MakeHttpPostRequestPay')

        //frame.removeEventListener("load", onLoadHandler)
    }

    //Redirection proceso de 3ds finger print
    async function DynamicFormRedirect3ds(objForm, TypeThree3ds) {
        debugger
        let Form;
        switch (TypeThree3ds) {
            case 1:
                Form = `<form id="FrmRedirect" name="threeDSMethodDataForm" method="post" action="${objForm.threeDSMethodURL}">
                         <input type="hidden" id="threeDSMethodData" name="threeDSMethodData" value="${objForm.threeDSMethodData}"/>
                         </form>`;

                $("#FormDynamic").append(Form)
                $("#FrmRedirect").submit();
                break;
            case 2:
                Form = `<iframe id="Modirum_iframe" name="tdsMmethodTgtFrame" height="10" width="10" style="display: none;"></iframe>
                    ${objForm.threeDSMethodURL}`;
                $("#FormDynamic").append(Form)

                let formThree = document.querySelector('form[name="tdsMmethodForm"]');
                let frame = document.getElementById('Modirum_iframe');
                Ref3 = objForm.TTId;
                frame.addEventListener('load', onLoadHandler);
                formThree.submit();

                break;
            default:
        }



    }


    function MessageCallback(event) {
        // Seguridad: solo acepta mensajes del mismo origen (ajusta esto si el iframe es de otro dominio)
        // if (event.origin !== window.location.origin) {
        //     return;
        // }
        // O: permite orígenes específicos
            
        console.log(event)
        if (event.data) {
            try {
                let message = typeof event.data === "string" ? JSON.parse(event.data) : event.data;

                console.log("Mensaje recibido del iframe:", message);

                if (message.Status == "00") {
                     
                    $("#modalIframe").hide();
                    // Muestra tu modal de espera si lo necesitas
                    mostrarModal()
                    if (message.cres && message.threeDSSessionData) {
                        // Tu lógica de procesamiento de 3ds challenge
                        const urlInput = $("#urlInput").val();
                        const jsonData = $("#jsonInput").val();
                        ProcessPayment = ProcessType.ChallengeThresDs;
                        requestInProgress = false;
                        console.info(Ref3)
                        cres = message.cres;
                        console.log(cres)
                        threeDSSessionData = message.threeDSSessionData;
                        SendTransaction(urlInput, jsonData, '/Test/MakeHttpPostRequestPay');
                    }
                              
                }
            } catch (e) {
                console.log("No se pudo parsear el mensaje recibido del iframe:", event.data);
            }
        }
    }
 

    //Redirection proceso de 3ds challenge
    async function DynamicFormRedirect3dsChallenge(objForm, TypeThree3ds) {
        let Form;
        switch (TypeThree3ds) {
            case 1:
                Form = `<form id="FrmRedirect" method="post" action="${objForm.action}">
                 <input name="creq"  type="hidden" value="${objForm.creq}">
                 <input name="threeDSSessionData"  type="hidden" value="${objForm.threeDSSessionData}">
                </form>`;

                $("#FormDynamic").append(Form);
                $("#FrmRedirect").submit();
                break;
            case 2:
                $("#modalIframe").show();
                $("#challengeFrame form").remove();

                Form = `<form id="FrmRedirectCha" target="challenge-threeDs" method="post" action="${objForm.ActionUrl}">
                             <input name="creq"  type="hidden" value="${objForm.creq}"   >
                             <input name="threeDSSessionData"  type="hidden" value="${objForm.threeDSSessionData}">
                         </form>`;

                Ref3 = objForm.TTId;
                $("#challengeFrame").append(Form);
                $("#FrmRedirectCha").submit();
            default:
        }
    }


    function decodeBase64UTF8(base64) {
        const bytes = Uint8Array.from(atob(base64), c => c.charCodeAt(0));
        return new TextDecoder().decode(bytes);
    }



</script>