var ALGORITMO = new Algoritmo();
var IDIOMA = new Idioma();
var ALGORITMO_SELECCIONADO = new Id();
var ALGORITMO_NUEVO = new Algoritmo();

var URL = "";
var URL_SOLO_MOVIL = "";
var PASOACTUAL = 0;
var PASOATRAS = 0;
var historialVentanas = [];
var historialPasos = [];
var historialPasosSoloSi = [];
var NIVEL = 0;
var UltimoTextoUsado = "";
var UltimaUrlUsada = "";
var historialUltimaUrlUsada = [];
var CambioPagina = false;
var idioma;
var db;
var IdiomaCorto;
$(document).ready(function () {
    onBlazorReady();
    DespuesDeCarga();
});

function createTable() {
    db.run("CREATE TABLE IF NOT EXISTS usuarios (id INT, nombre TEXT)");
}

function insertData(id, nombre) {
    db.run("INSERT INTO usuarios (id, nombre) VALUES (?, ?)", [id, nombre]);
}

function getData() {
    //debugger;
    var results = db.exec("SELECT * FROM usuarios");
    var data = results[0].values;

    // Hacer algo con los datos obtenidos
}

function isMobile() {
    return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);
}

function isWindows() {
    return /Win/i.test(navigator.platform);
}

function isMac() {
    return /Mac/i.test(navigator.platform);
}

function isMobileWebView() {
    var userAgent = navigator.userAgent;
    var isWebView = /(iPhone|iPod|iPad|Android|webOS|BlackBerry|IEMobile|Opera Mini)/i.test(userAgent);
    var isMobile = /Mobile/i.test(userAgent);

    return isWebView && isMobile;
}

function isWindowsUWPWebView() {
    var userAgent = navigator.userAgent;
    var isWindowsUWP = /Windows NT/i.test(userAgent) && /ARM|Windows\sPhone|Win64|WOW64/i.test(userAgent);
    var isWebView = /WebView/i.test(userAgent);

    return isWindowsUWP || isWebView;
}

function ConfiguracionIdiomaMovil(idiomaCorto) {
    DotNet.invokeMethodAsync('OPS', 'ObtenerIdiomaJSON')
        .then(fileBytes => {
            IDIOMA = new Idioma();
            IDIOMA = fileBytes[0];
            if (IDIOMA.nombre != null && IDIOMA.nombre != undefined) {
                idiomaCorto = IDIOMA.nombre;
            }
            SetearIdioma(idiomaCorto);
        })
        .catch(error => {
            SetearIdioma(idiomaCorto);
        });
}

function SetearIdioma(idiomaCorto) {

    var initialLanguage = $("html").attr("lang") || "en";
    if (IdiomaCorto == undefined) {
        IdiomaCorto = initialLanguage;
    }
    switch (idiomaCorto) {
        case "en":
            $("#Button_INAL_Idiomas").removeClass("flag-english").addClass("flag-english");

            $("#Radio_IDIO_English").prop("checked", true);
            idioma = 'English'
            break;
        case "es":
            $("#Button_INAL_Idiomas").removeClass("flag-english").addClass("flag-spanish");

            $("#Radio_IDIO_Spanish").prop("checked", true);
            idioma = 'Spanish'
            break;
        case "pt":
            $("#Button_INAL_Idiomas").removeClass("flag-english").addClass("flag-portuguese");

            $("#Radio_IDIO_Portuguese").prop("checked", true);
            idioma = 'Portuguese'
            break;
    }
    changeLanguage(idiomaCorto);
}

function DespuesDeCarga() {
    URL = window.location.pathname.toLowerCase();
    var idiomaCompleto = navigator.language || navigator.userLanguage;
    IdiomaCorto = "en";// idiomaCompleto.substring(0, 2);
    var timerId = setTimeout(function () {

        if ((isMobile() && isMobileWebView()) || (isWindows() && isWindowsUWPWebView()) || (isMac && isMobileWebView())) {
            try {
                ConfiguracionIdiomaMovil(IdiomaCorto)
                clearTimeout(timerId);
            } catch (e) {
                var idiomaGuardado = localStorage.getItem('idiomaSeleccionado');
                if (idiomaGuardado != null && idiomaGuardado != undefined) {
                    IdiomaCorto = idiomaGuardado;
                }
                SetearIdioma(IdiomaCorto);
            }
        } else {

            var idiomaGuardado = localStorage.getItem('idiomaSeleccionado');
            if (idiomaGuardado != null && idiomaGuardado != undefined) {
                IdiomaCorto = idiomaGuardado;
            }
            SetearIdioma(IdiomaCorto);
            clearTimeout(timerId);
        }

        if (URL.includes("graficaalgoritmo")) {
            var grafico = "";
            if (ALGORITMO_SELECCIONADO.graphics != undefined) {
                grafico = ALGORITMO_SELECCIONADO.graphics.diagramAll;
            }
            $('#ImageAlgoritmoZoom').attr("src", URL_SOLO_MOVIL + "/api/ImagenSVGPrueba/" + grafico + "/" + IdiomaCorto)
        }

    }, 500);



    //debugger;
    ALGORITMO_SELECCIONADO = JSON.parse(localStorage.getItem('algoritmoSeleccionado'));
    if (URL.includes("inicioalgoritmo")) {

        historialUltimaUrlUsada = [];
        historialPasos = [];
        nivel = 0;
        localStorage.setItem('UltimaUrlUsada', JSON.stringify(historialUltimaUrlUsada));
        localStorage.setItem('nivel', nivel);
        localStorage.setItem('pasos', JSON.stringify(historialPasos));

    }
    if (URL.includes("paso1algoritmo")) {
        $('body').css('background-color', '#F6F6F6');
        return;
    }
    if (URL.includes("entradaalgoritmo")) {

        historialPasos = [];
        nivel = 0;
        localStorage.setItem('nivel', nivel);
        localStorage.setItem('pasos', JSON.stringify(historialPasos));

        $('body').css('background-color', '#F6F6F6');
        return;
    }
    if (URL.includes("levelalgoritmo")) {
        $('body').css('background-color', '#F6F6F6');
        historialPasos = JSON.parse(localStorage.getItem('pasos'));
        NIVEL = localStorage.getItem('nivel');
        return;
    }
    if (URL.includes("graficaalgoritmo")) {
        $('body').css('background-color', '#F6F6F6');
        return;
    }
}

function onBlazorReady() {

    /*
    ////debugger;
    config = {
        locateFile: filename => `/dist/${filename}`
    }
    // The `initSqlJs` function is globally provided by all of the main dist files if loaded in the browser.
    // We must specify this locateFile function if we are loading a wasm file from anywhere other than the current html page's folder.
    initSqlJs(config).then(function (SQL) {
        //Create the database
        //const db = new SQL.Database();
        // Run a query without reading the results
        //db.run("CREATE TABLE test (col1, col2);");
        // Insert two rows: (1,111) and (2,222)
        //db.run("INSERT INTO test VALUES (?,?), (?,?)", [1,"Prueba",2,222]);

        // Prepare a statement

        DotNet.invokeMethodAsync('OPS', 'ObtenerBaseDatos')
            .then(fileBytes => {
                //debugger;
                const uInt8Array = new Uint8Array(fileBytes);
                const db = new SQL.Database(uInt8Array);
                const contents = db.exec("SELECT * FROM test");
                var resultString = JSON.stringify(contents);
                // Muestra el resultado en un alert
                alert(resultString);


            })
            .catch(error => {
                // Manejar el error si ocurre
                console.error(error);
            });


        //const xhr = new XMLHttpRequest();
        //// For example: https://github.com/lerocha/chinook-database/raw/master/ChinookDatabase/DataSources/Chinook_Sqlite.sqlite
        //xhr.open('GET', '/dist/database1.sqlite', true);
        //xhr.responseType = 'arraybuffer';

        //xhr.onload = e => {
        //    const uInt8Array = new Uint8Array(xhr.response);
        //    const db = new SQL.Database(uInt8Array);
        //    const contents = db.exec("SELECT * FROM test");
        //    var resultString = JSON.stringify(contents);

        //    // Muestra el resultado en un alert
        //    alert(resultString);
        //    // contents is now [{columns:['col1','col2',...], values:[[first row], [second row], ...]}]
        //};
        //xhr.send();

    });
    */

    if ((isMobile() && isMobileWebView()) || (isWindows() && isWindowsUWPWebView()) || (isMac && isMobileWebView())) {
        URL_SOLO_MOVIL = "https://ops.tactomotion.com/";
    }
    var navigation = window.performance.navigation;

    // Verificar el tipo de navegación
    if (navigation.type === navigation.TYPE_RELOAD) {
        // Refresco de página
        CambioPagina = false;
    } else if (navigation.type === navigation.TYPE_NAVIGATE) {
        // Cambio de página
        CambioPagina = true;

    }

    $(window).on('pagehide', function () {
        if (CambioPagina) {
            if (!URL.includes("levelalgoritmo")) {
                GuardarUltimaURL();
            }


        }
    });

    URL = window.location.pathname.toLowerCase();
    // 'contain'
    if (URL.includes("graficaalgoritmo")) {
        DespuesDeCarga();

        setTimeout(function () {



            $('#ImageAlgoritmoZoom').apImageZoom({
                cssWrapperClass: 'custom-wrapper-class'
                , autoCenter: true
                , loadingAnimation: 'throbber'
                , minZoom: 0.4
                , maxZoom: true
                , maxZoom: 20.0
                , hammerPluginEnabled: true
                , hardwareAcceleration: false
            });


            $('#zoom-to').click(function () {
                $('#ImageAlgoritmoZoom').apImageZoom('zoom', 0.7);
            });
            $('#zoom-in').click(function () {
                $('#ImageAlgoritmoZoom').apImageZoom('zoomIn');
            });
            $('#zoom-out').click(function () {
                $('#ImageAlgoritmoZoom').apImageZoom('zoomOut');
            });
            $('#reset').click(function () {
                $('#ImageAlgoritmoZoom').apImageZoom('reset');
            });
            $('#disable').click(function () {
                $('#ImageAlgoritmoZoom').apImageZoom('disable');
            });
            $('#enable').click(function () {
                $('#ImageAlgoritmoZoom').apImageZoom('enable');
            });
            $('#autoCenter').click(function () {
                var currentState = $('#ImageAlgoritmoZoom').apImageZoom('option', 'autoCenter');
                $('#ImageAlgoritmoZoom').apImageZoom('option', { 'autoCenter': !currentState });
                if (currentState) {
                    $(this).attr('value', 'Enable AutoCenter');
                }
                else {
                    $(this).attr('value', 'Disable AutoCenter');
                }
            });

            var currentState = $('#ImageAlgoritmoZoom').apImageZoom('option', 'autoCenter');
            $('#ImageAlgoritmoZoom').apImageZoom('option', { 'autoCenter': !currentState });
            if (currentState) {
                $(this).attr('value', 'Enable AutoCenter');
            }
            else {
                $(this).attr('value', 'Disable AutoCenter');
            }
        }, 1000); // Cambiar después de 2 segundos (2000 milisegundos)
    }


    if (URL.includes("inicioalgoritmo") || URL.includes("entradaalgoritmo") || URL.includes("paso1algoritmo") || URL.includes("levelalgoritmo") || URL.includes("graficaalgoritmo")) {
        AbrirCargando();
        $.ajax({
            url: URL_SOLO_MOVIL + '/',
            type: 'HEAD',
            success: function () {
                $.ajax({
                    url: URL_SOLO_MOVIL + '/api/Algoritmo',
                    type: 'POST',
                    dataType: 'json',
                    contentType: 'application/json',
                    data: JSON.stringify({ campo1: 'valor1', campo2: 'valor2' }),
                    success: function (data) {
                        //debugger;
                        ALGORITMO = data[0];
                        var contenido;

                        if (URL.includes("inicioalgoritmo")) {
                            filtrarPorTexto("");
                            CerrarCargando();
                        }

                        if (URL.includes("entradaalgoritmo") || URL.includes("paso1algoritmo") || URL.includes("levelalgoritmo") || URL.includes("graficaalgoritmo")) {
                            var contenido = ALGORITMO_SELECCIONADO;

                     
                            var titleKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1); 
                            var titleShortKey = 'titleShort' + idioma.charAt(0).toUpperCase() + idioma.slice(1);

                            $('#BanerAzul').html(contenido.title[titleKey]);
                            $('#BanerTitulo').html(contenido.titleShort[titleShortKey]);
                            CerrarCargando();
                        }

                        if (URL.includes("paso1algoritmo")) {
                            if (PASOACTUAL == 0) {
                                PASOACTUAL = 1;
                                CargarDatos(contenido, PASOACTUAL, false, false);
                            }

                        }

                        if (URL.includes("levelalgoritmo")) {
                            if (PASOACTUAL == 0) {
                                PASOACTUAL = 1;
                                CargarPasosAnteriores(contenido, PASOACTUAL);
                                DespuesDeCarga();
                            }
                        }
                    },
                    error: function (xhr, status, error) {
                        console.log('Hubo un error al hacer la llamada POST');
                        console.log(error);
                    }
                });
            },
            error: function () {

                DotNet.invokeMethodAsync('OPS', 'ObtenerBaseDatosLocalJSON')
                    .then(fileBytes => {
                        //debugger;
                        ALGORITMO = new Algoritmo();
                        ALGORITMO = fileBytes[0];
                        var contenido;

                        if (URL.includes("inicioalgoritmo")) {
                            filtrarPorTexto("");
                            CerrarCargando();
                        }

                        if (URL.includes("entradaalgoritmo") || URL.includes("paso1algoritmo") || URL.includes("levelalgoritmo")) {
                            var contenido = ALGORITMO_SELECCIONADO;

                            var titleKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);
                            var titleShortKey = 'titleShort' + idioma.charAt(0).toUpperCase() + idioma.slice(1);

                            $('#BanerAzul').html(contenido.title[titleKey]);
                            $('#BanerTitulo').html(contenido.titleShort[titleShortKey]);
                            CerrarCargando();
                        }

                        if (URL.includes("paso1algoritmo")) {
                            if (PASOACTUAL == 0) {
                                PASOACTUAL = 1;
                                CargarDatos(contenido, PASOACTUAL, false, false);
                            }

                        }

                        if (URL.includes("levelalgoritmo")) {
                            if (PASOACTUAL == 0) {
                                PASOACTUAL = 1;
                                CargarPasosAnteriores(contenido, PASOACTUAL);
                                DespuesDeCarga();
                            }
                        }

                    })
                    .catch(error => {
                        // Manejar el error si ocurre
                        console.error(error);
                    });
            }
        });

    }

    $('#example_01').change(function () {
        if (this.checked) {
            $('#Button_PRIN_Enter').prop('disabled', false);
        } else {
            $('#Button_PRIN_Enter').prop('disabled', true);
        }
    });

    $('#Button_PRIN_Enter').click(function () {
        window.location.replace("/InicioAlgoritmo/");
    });

    $('#Button_INIC_InicioAlgoritmo').click(function () {
        window.location.replace("/Paso1Algoritmo/");
    });

    $('#Button_INAL_Idiomas').click(function () {
        AbrirModalIdiomas();
    });

    $(".big-radio").change(function () {
        var selectedLanguage = $(this).val();
        if ((isMobile() && isMobileWebView()) || (isWindows() && isWindowsUWPWebView()) || (isMac && isMobileWebView())) {
            try {
                guardarIdioma(selectedLanguage);
            } catch (e) {
                localStorage.setItem('idiomaSeleccionado', selectedLanguage);
                location.reload();
            }
        } else {
            localStorage.setItem('idiomaSeleccionado', selectedLanguage);
            location.reload();
        }
    });

    $('#listaAlgoritmos').on('click', 'li', function () {
        //debugger;
        var id = $(this).attr('id');
        ALGORITMO_SELECCIONADO = buscarPorCodigo(id);
        localStorage.setItem('algoritmoSeleccionado', JSON.stringify(ALGORITMO_SELECCIONADO));
        window.location.replace("/EntradaAlgoritmo/");
    });

    $('#ButtonSI').click(function () {
        cambiarVentana(PASOACTUAL);
        if (PASOACTUAL == $('#ButtonSI').attr('data-valor')) {
            alert("Ya no hay mas pasos");
        } else {
            PASOACTUAL = $('#ButtonSI').attr('data-valor');
            CargarDatos(ALGORITMO_SELECCIONADO, PASOACTUAL, true, false);
        }

    });

    $('#ButtonNO').click(function () {
        cambiarVentana(PASOACTUAL);
        if (PASOACTUAL == $('#ButtonNO').attr('data-valor')) {
            alert("Ya no hay mas pasos");
        } else {
            PASOACTUAL = $('#ButtonNO').attr('data-valor');
            CargarDatos(ALGORITMO_SELECCIONADO, PASOACTUAL, false, false);
        }
    });

    $('#ButtonNOSABE').click(function () {
        cambiarVentana(PASOACTUAL);
        if (PASOACTUAL == $('#ButtonNOSABE').attr('data-valor')) {
            alert("Ya no hay mas pasos");
        } else {
            PASOACTUAL = $('#ButtonNOSABE').attr('data-valor');
            CargarDatos(ALGORITMO_SELECCIONADO, PASOACTUAL, false, false);
        }
    });

    $('#ButtonAtras').click(function () {
        retroceder();
    });

    $('#ButtonAtrasIndividual').click(function () {
        retrocederUltimaVentana();
    });

    $('#ButtonPDF').click(function () {
        var grafico = "";
        if (ALGORITMO_SELECCIONADO.graphics != undefined) {
            grafico = ALGORITMO_SELECCIONADO.graphics.diagramAll;
        }
        descargarPDF(URL_SOLO_MOVIL + '/api/ExportarSVGaPDF/' + grafico + '/' + IdiomaCorto);
    });

    $('#ButtonGraficaAlgoritmo').click(function () {
        window.location.replace("/GraficaAlgoritmo/");
    });


    $('#Button_BACK_Cerrar').click(function () {
        CerrarModalEspecial();
        CerrarModalIdiomas();
    });

    $('#Button_IDIO_Cerrar').click(function () {
        CerrarModalIdiomas();
    });

    $('#Button_LEVE_Over').click(function () {

        historialUltimaUrlUsada = [];
        historialPasos = [];
        nivel = 0;
        localStorage.setItem('UltimaUrlUsada', JSON.stringify(historialUltimaUrlUsada));
        localStorage.setItem('nivel', nivel);
        localStorage.setItem('pasos', JSON.stringify(historialPasos));

        window.location.replace("/EntradaAlgoritmo/");
    });

    $("#TextBox_INAL_Busqueda").on("keyup", function (e) {
        var input = $(this);
        var val = input.val();

        if (input.data("lastval") !== val) {
            input.data("lastval", val);
            // Tu código de filtrado aquí
            filtrarPorTexto(val);
        }
    });
};

function filtrarPorTexto(searchTerm) {
    ALGORITMO_NUEVO = new Algoritmo();
    for (var i = 0; i < ALGORITMO.ids.length; i++) {
        var algoritmo = new Id();
        algoritmo = ALGORITMO.ids[i];
        algoritmo.codigo = (i + 1);
        ALGORITMO_NUEVO.ids.push(algoritmo);
    }

    //debugger;

    ALGORITMO_NUEVO.ids.sort(function (a, b) {
        var titletKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);
        var titleA = a.title[titletKey].toLowerCase();
        var titleB = b.title[titletKey].toLowerCase();
        if (titleA < titleB) {
            return -1;
        }
        if (titleA > titleB) {
            return 1;
        }
        return 0;
    });

    var grupos = {};
    ALGORITMO_NUEVO.ids.forEach(function (id) {
        var titletKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);

        var letra = id.title[titletKey].charAt(0).toUpperCase();
        if (!grupos[letra]) {
            grupos[letra] = [];
        }
        grupos[letra].push(id);
    });

    for (var letra in grupos) {
        var grupo = grupos[letra];
        var letraElemento = $("<li>").addClass("list-group-item active grisLista").text(letra);
        $("#listaAlgoritmos").append(letraElemento);
        grupo.forEach(function (id) {
            var elemento = $("<li>").addClass("list-group-item border-0 mx-3 border-bottom border-dark").attr("id", id.codigo);
            var titletKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);

            var parrafo = $("<p>").addClass("text-justify").html(id.title[titletKey]);
            elemento.append(parrafo);
            $("#listaAlgoritmos").append(elemento);
        });
        $("#listaAlgoritmos").append('<hr>');
    }

    // Limpiar la lista de elementos
    $("#listaAlgoritmos").empty();

    for (var letra in grupos) {
        var grupo = grupos[letra];
        var grupoFiltrado = grupo.filter(function (id) {
            var titletKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);
            return id.title[titletKey].toLowerCase();
        });

        if (grupoFiltrado.length > 0) {

            var letraElemento = $("<li>").addClass("list-group-item active grisLista").text(letra);
            $("#listaAlgoritmos").append(letraElemento);

            grupoFiltrado.forEach(function (id) {
                var titletKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);

                if (id.title[titletKey].toLowerCase().includes(searchTerm.toLowerCase())) {
                    var elemento = $("<li>").addClass("list-group-item border-0 mx-3 border-bottom border-dark").attr("id", id.codigo);
                    var parrafo = $("<p>").addClass("text-justify").html(id.title[titletKey]);
                    elemento.append(parrafo);
                    $("#listaAlgoritmos").append(elemento);
                }
            });

            $("#listaAlgoritmos").append('<hr>');
        }
    }
}

function GuardarUltimaURL() {

    historialUltimaUrlUsada = JSON.parse(localStorage.getItem('UltimaUrlUsada'));

    UltimaUrlUsada = window.location.pathname.toLowerCase();
    var nuevaCadena = UltimaUrlUsada.replace(/^\/|\/$/g, "");
    historialUltimaUrlUsada.push(nuevaCadena);
    //alert(JSON.stringify(historialUltimaUrlUsada));
    localStorage.setItem('UltimaUrlUsada', JSON.stringify(historialUltimaUrlUsada));
}

function retrocederUltimaVentana() {
    CambioPagina = false;
    historialUltimaUrlUsada = JSON.parse(localStorage.getItem('UltimaUrlUsada'));
    //alert(JSON.stringify(historialUltimaUrlUsada));

    var ultimaVentana = historialUltimaUrlUsada[historialUltimaUrlUsada.length - 1];
    historialUltimaUrlUsada.pop();
    localStorage.setItem('UltimaUrlUsada', JSON.stringify(historialUltimaUrlUsada));
    if (ultimaVentana != undefined) {
        window.location.replace(ultimaVentana);
    } else {
        window.location.replace("InicioAlgoritmo");
    }
}

function CargarDatos(contenido, paso, sino, removiendo) {
    AbrirCargando();

    if (typeof paso != "number" && paso.indexOf("Level") !== -1) {

        var matches = paso.match(/\d+[a-zA-Z]*$/);

        if (matches) {
            var nivel = matches[0];
            localStorage.setItem('pasos', JSON.stringify(historialPasos));
            localStorage.setItem('nivel', nivel);
        } else {
            console.log("No se encontró un número al final.");
        }

        window.location.replace("/LevelAlgoritmo/");
    } else {
        var item = contenido.statements[paso];


        if (item != null) {


            var statementKey = 'statementText' + idioma.charAt(0).toUpperCase() + idioma.slice(1);

            if (!removiendo) {
                agregarPaso(item.statementText[statementKey], sino);
                UltimoTextoUsado = item.statementText[statementKey];
            } else {
                UltimoTextoUsado = item.statementText[statementKey];
            }

            $('#BanerBlanco').html(item.statementText[statementKey]);
            $('#ButtonSI').attr('data-valor', item.yesTakesTo);
            $('#ButtonNO').attr('data-valor', item.noTakesTo);
            $('#ButtonNOSABE').attr('data-valor', item.dontTakesTo);
            if (item.dontTakesTo == null || item.dontTakesTo == undefined) {
                $("#Panel_NoSabe").css({ "visibility": "hidden" });
                $("#Panel_NoSabe").css({ "display": "none" });

                $("#ButtonNOSABE").css({ "visibility": "hidden" });
                $("#ButtonNOSABE").css({ "display": "none" });
            } else {
                if (item.dontTakesTo != null || item.dontTakesTo != undefined) {
                    $("#Panel_NoSabe").css({ "visibility": "visible" });
                    $("#Panel_NoSabe").css({ "display": "block" });

                    $("#ButtonNOSABE").css({ "visibility": "visible" });
                    $("#ButtonNOSABE").css({ "display": "block" });
                }
            }
            $("#BotonesVerdes").empty();
            for (var key in item) {
                if (key.startsWith('reference') && item[key] != null) {
                    var letter = key.slice(-1).toLowerCase();
                    var referenceText = item[key]['reference' + letter.toUpperCase() + 'text' + idioma];
                    var html = '<div class="col-12 py-2" style="text-align:left;">\
                                                        <button type="button" class="Button_PAS1_Reference btn btn-default btn-square d-flex align-items-center" style="background-color:white; border:1px solid #ff671b; border-radius: 15px;">\
                                                            <div class="circle-container">\
                                                                <p class="circle-content  text-lowercase unaSolaLineaTitulo">' + letter + '</p>\
                                                            </div>\
                                                            <div class="unaSolaLinea">' +
                        referenceText +
                        '</div><div class="masTexto">></div>\
                                                            </button>\
                                                        </div>';

                    // Agregar el HTML generado al contenedor
                    $("#BotonesVerdes").append(html);
                }
            }


            if (item.appendixA != null) {

                var appendixKey = 'appendixAText' + idioma.charAt(0).toUpperCase() + idioma.slice(1);


                $("#BotonesVerdes").append('<div class="col-12 py-2" style="text-align:left;">\
                                                        <button type="button" class="Button_PAS1_Reference btn btn-default btn-square d-flex align-items-center" style="background-color:white; border:1px solid #ff671b; border-radius: 15px;">\
                                                            <span class=" text-capitalize unaSolaLineaTitulo" style="background-color: #ff671b; height: 28px; padding-top: 1px;  border-radius: 15px;">Appendix A</span>\
                                                            <div class="unaSolaLinea" style="width: 210px;">' +
                    item.appendixA[appendixKey] +
                    '</div><div class="masTexto">></div>\
                                                            </button>\
                                                        </div>');
            }


            if (item.tables != null) {
                var nombreTabla = "";
                var contadorTabla = 0;
                item.tables.forEach(table => {
                    contadorTabla += 1;
                    switch (RetornarIdiomaCorto()) {
                        case "en":
                            nombreTabla = "Table " + contadorTabla;
                            break;
                        case "es":
                            nombreTabla = "Tabla " + contadorTabla;
                            break;
                        case "pt":
                            nombreTabla = "Tabela " + contadorTabla;
                            break;
                        default:
                            nombreTabla = "Table " + contadorTabla;
                            break;
                    }


                    const tableElement = $('<table class="table"></table>');
                    const tableCaption = $('<p style="text-align: left; padding-left: 10px;">' + table['tablaText' + idioma] + '</p>');

                    var titulo = true;
                    table.rows.forEach(row => {
                        var rowElement = $('<tr></tr>');
                        if (titulo) {

                            var clase = false;
                            if (row['clase'] != null && row['clase'] != "") {
                                clase = true;
                            }

                            if (row['title' + idioma] != null && row['title' + idioma] != "") {
                                if (clase) {
                                    rowElement.append('<td>Class</td>');
                                }
                                rowElement.append('<td>Title</td>');
                                rowElement.append('<td>Description</td>');

                            } else {
                                if (clase) {
                                    rowElement.append('<td>Class</td>');
                                }
                                rowElement.append('<td>Description</td>');
                            }
                            tableElement.append(rowElement);
                            titulo = false;
                        }

                        rowElement = $('<tr></tr>');

                        var clase = false;
                        if (row['clase'] != null && row['clase'] != "") {
                            clase = true;
                        }

                        if (row['title' + idioma] != null && row['title' + idioma] != "") {
                            if (clase) {
                                rowElement.append('<td>' + row['clase'] + '</td>');
                            }
                            rowElement.append('<td>' + row['title' + idioma] + '</td>');
                            rowElement.append('<td>' + row['description' + idioma] + '</td>');
                        } else {
                            if (clase) {
                                rowElement.append('<td>' + row['clase'] + '</td>');
                            }
                            rowElement.append('<td  colspan="2">' + row['description' + idioma] + '</td>');
                        }
                        
                        tableElement.append(rowElement);
                    });

                    $("#BotonesVerdes").append('<div class="col-12 py-2 " style="text-align:left; height: 50px;">\
                                                        <button type="button" class="Button_PAS1_Reference btn btn-default btn-square d-flex align-items-center" style="background-color:white; border:1px solid #ff671b; border-radius: 15px; height: 40px;">\
                                                            <span class=" text-capitalize unaSolaLineaTitulo PanelTabla" style="background-color: #ff671b; height: 28px; padding-top: 1px;  border-radius: 15px;">' + nombreTabla + '</span>\
                                                            <div class="unaSolaLinea" style="width: 70%; height: 25px;">' +
                        tableCaption.prop('outerHTML') + tableElement.prop('outerHTML') +
                        '</div><div class="masTexto">></div>\
                                                            </button>\
                                                        </div>');
                });
            }

            $("#PanelRecorridoAnterior").empty();
            if (historialPasosSoloSi.length > 0) {
                $("#PanelRecorridoAnterior").append("<h6 style='text-align: center;'><b class='translatable' data-translation-html-key='titulo_registro'>Record:</b></h6>");
                for (var itemPaso = historialPasosSoloSi.length - 1; itemPaso >= 0; itemPaso--) {
                    $("#PanelRecorridoAnterior").append('<div class="col-12 py-3 pl-10" style="text-align:left;">\
                                    <button type = "button"   class= " btn btn-default btn-square d-flex align-items-center" style = "background-color:white; border:1px solid #cccccc; border-radius: 15px;" >\
                                            <span class="bg-success rounded-circle w20"></span>\
                                            <div class="d-flex flex-grow-1" style="padding-left: 5px;">\
                                                <p class="m-0" style="text-align: left;">' +
                                                historialPasosSoloSi[itemPaso]
                                                + ' </p>\
                                            </div>\
                                        </button >\
                                    </div > ');
                }
                DespuesDeCarga();
            }

            $('.Button_PAS1_Reference').click(function () {
                var texto = $(this).find(".unaSolaLinea").html();
                var titulo = $(this).find(".unaSolaLineaTitulo").html();
                var modalEspecial = $(".alert_box");
                if (texto.indexOf("Appendix") !== -1 ) {
                    $("#ModalEspecialTexto").css({ "text-align": "justify" });
                    $("#ModalEspecialTexto").css({ "font-size": "13px" });
                    modalEspecial.find(".icon").removeClass("icon").addClass("icon-extendido");
                } else {
                    if (titulo.indexOf("Tab") !== -1) {
                        $("#ModalEspecialTexto").css({ "text-align": "justify" });
                        $("#ModalEspecialTexto").css({ "font-size": "13px" });
                        modalEspecial.find(".icon").removeClass("icon").addClass("icon-extendido");
                    } else {
                        modalEspecial.find(".icon-extendido").removeClass("icon-extendido").addClass("icon");
                        $("#ModalEspecialTexto").css({ "text-align": '' });
                        $("#ModalEspecialTexto").css({ "font-size": '' });
                    }

                }
                ModalEspecial(titulo, texto);
                AbrirModalEspecial();
            });
            CerrarCargando();
        } else {
            CerrarCargando();
            alert("No existe la ventana");
        }
    }
}

function RetornarIdiomaCorto() {
    var idiomaCompleto = navigator.language || navigator.userLanguage;
    IdiomaCorto = idiomaCompleto.substring(0, 2);
    var idiomaGuardado = localStorage.getItem('idiomaSeleccionado');
    if (idiomaGuardado != undefined) {
        IdiomaCorto = idiomaGuardado;
    }
    return IdiomaCorto;
}


function CargarPasosAnteriores(contenido, paso) {
    AbrirCargando();
    var item = contenido.statements[paso];
    if (item != null) {

        if (NIVEL == 4) {
            $("#panel_nivel4").show();
        } else {
            $("#panel_nivel4").hide();
        }
        switch (RetornarIdiomaCorto()) {
            case "en":
                $('#LabelLevel').html("Level " + NIVEL);
                break;
            case "es":
                $('#LabelLevel').html("Nivel " + NIVEL);
                break;
            case "pt":
                $('#LabelLevel').html("Nível " + NIVEL);
                break;
            default:
                $('#LabelLevel').html("Level " + NIVEL);
                break;
        }
        $("#PanelRecorridoAnterior").empty();

        if (NIVEL != "5") {
            for (var itemPaso in historialPasos) {
                $("#PanelRecorridoAnterior").append('<div class="col-12 py-3 pl-10" style="text-align:left;">\
                                    <button type = "button"  class= " btn btn-default btn-square d-flex align-items-center" style = "background-color:white; border:1px solid #cccccc; border-radius: 15px; padding: 10px;" >\
                                            <span class="bg-success rounded-circle w20"></span>\
                                            <div class="d-flex flex-grow-1" style="padding-left: 5px;>"\
                                                <p class="m-0" style="text-align: left;">' +
                                                historialPasos[itemPaso]
                                                + ' </p>\
                                            </div>\
                                        </button >\
                                    </div > ');

            }
        } else {
            var contenido = ALGORITMO_SELECCIONADO;

            var titleKey = 'title' + idioma.charAt(0).toUpperCase() + idioma.slice(1);
            var titleShortKey = 'titleShort' + idioma.charAt(0).toUpperCase() + idioma.slice(1);


            $("#PanelRecorridoAnterior").append('<div class="col-12 py-3 pl-10" style="text-align:center;">\
                                            <div>\
                                                <p class="m-0" style="text-align: center;" > ' +
                '<div class="translatable" data-translation-html-key="titulo_registro_descripcion"></div><div>' + contenido.title[titleKey] + '</div></p>\
                                            </div>\
                                    </div > ');
        }


        CerrarCargando();
    } else {
        CerrarCargando();
        alert("No existe la ventana");
    }
}


function cambiarVentana(ventana) {
    historialVentanas.push(ventana);
}

function agregarPaso(paso, sino) {
    historialPasos.push(paso);
    if (sino) {
        historialPasosSoloSi.push(UltimoTextoUsado);
    }
}

function retroceder() {
    var ultimaVentana = historialVentanas[historialVentanas.length - 1];
    var ultimaVentanaTexto = historialPasos[historialPasos.length - 1];
    console.log(ultimaVentanaTexto);
    console.log(historialPasos.length);
    historialVentanas.pop();
    historialPasos.pop();
    if (historialVentanas.length == 0) {
        historialPasosSoloSi.splice(0, historialPasosSoloSi.length);
        historialPasos.splice(0, historialPasos.length);
    } else {
        console.log(historialPasos.length);
        if (historialPasosSoloSi.includes(ultimaVentanaTexto)) {
            historialPasosSoloSi.pop();
        } else {
            ultimaVentanaTexto = historialPasos[historialPasos.length - 1];
            console.log(ultimaVentanaTexto);
            if (historialPasosSoloSi.includes(ultimaVentanaTexto)) {
                historialPasosSoloSi.pop();
            }
        }
    }

    if (ultimaVentana != null) {
        PASOACTUAL = ultimaVentana;
        CargarDatos(ALGORITMO_SELECCIONADO, ultimaVentana, false, true);
    } else {
        retrocederUltimaVentana();
    }
}

function AbrirCargando() {
    $("#PanelCargando").css({ "visibility": "visible" });
}
function CerrarCargando() {
    $("#PanelCargando").css({ "visibility": "hidden" });
}

function AbrirModalEspecial() {
    $("#ModalEspecial").css({ "visibility": "visible" });
}
function CerrarModalEspecial() {
    $("#ModalEspecial").css({ "visibility": "hidden" });
}

function AbrirModalIdiomas() {
    $("#ModalIdiomas").css({ "visibility": "visible" });
}
function CerrarModalIdiomas() {
    $("#ModalIdiomas").css({ "visibility": "hidden" });
}


function ModalEspecial(titulo, texto) {
    $("#ModalEspecialTitulo").html(titulo);
    $("#ModalEspecialTexto").html(texto);
}

function buscarPorCodigo(codigoBuscado) {
    //debugger;
    var elementoEncontrado = ALGORITMO_NUEVO.ids.find(function (item) {
        return item.codigo === parseInt(codigoBuscado);
    });
    return elementoEncontrado;
}

var translations = {};

function loadTranslations(language) {
    $.getJSON("_content/OPS.Multiplataforma/idiomas/es/recursos.json", function (data) {
        translations = data;
        updateTexts(language);
    });
}

function updateTexts(language) {
 
    $(".translatable").each(function () {
        var translationKey = $(this).data("translation-key");
        var translation = translations[language] && translations[language][translationKey];
        $(this).text(translation || $(this).text());
        translationKey = null;
        translationKey = $(this).data("translation-place-key");
        if (translationKey != null && translationKey != undefined) {
            var translation = translations[language] && translations[language][translationKey];
            $(this).attr("placeholder", translation || "");
        }
        translationKey = null;
        translationKey = $(this).data("translation-html-key");

        if (translationKey != null && translationKey != undefined) {
            var translation = translations[language] && translations[language][translationKey];
            $(this).html(translation || "");
        }
    });
}

function changeLanguage(language) {
    $("html").attr("lang", language);
    loadTranslations(language);
}

function guardarIdioma(language) {
    DotNet.invokeMethodAsync('OPS', 'GuardarIdiomaJSON', language)
        .then(fileBytes => {
            changeLanguage(language);
            location.reload(); 
        })
        .catch(error => {

        });
}

function descargarPDF(url) {
    var a = document.createElement('a');
    a.href = url;
    a.download = 'nombre-del-archivo.pdf'; // Puedes especificar un nombre de archivo personalizado aquí
    a.style.display = 'none';
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
}