(function () {
    "use strict";

    function iniciar() {
        var panel = document.getElementById("panel-puja");

        if (!panel || panel.dataset.iniciado === "true") {
            return;
        }

        panel.dataset.iniciado = "true";

        var formulario = document.getElementById("form-puja");
        var monto = document.getElementById("puja-monto");
        var boton = document.getElementById("puja-enviar");
        var mensaje = document.getElementById("puja-mensaje");
        var avisoSaldo = document.getElementById("puja-sin-saldo");
        var saldoElemento = document.getElementById("puja-saldo");

        var estado = null;
        var saldo = null;
        var consultando = false;
        var enviando = false;

        var formato = new Intl.NumberFormat("es-CR");
        var fechas = new Intl.DateTimeFormat("es-CR", {
            timeZone: "America/Costa_Rica",
            dateStyle: "short",
            timeStyle: "short"
        });

        function mostrarMensaje(texto, tipo) {
            mensaje.className = "alert alert-" + tipo;
            mensaje.textContent = texto;
        }

        function fechaUtc(valor) {
            var texto = String(valor);

            if (!/(Z|[+-]\d{2}:\d{2})$/i.test(texto)) {
                texto += "Z";
            }

            return new Date(texto);
        }

        function actualizarBoton() {
            if (!boton || !estado || saldo === null) {
                return;
            }

            var activa = estado.Estado === "Activa";
            var vencida = fechaUtc(estado.FechaCierreUtc).getTime()
                <= Date.now();

            var liderando = estado.AliasLider
                && estado.AliasLider === panel.dataset.alias;

            var valor = Number(monto.value);
            var insuficiente = saldo < estado.PujaMinima
                || (Number.isInteger(valor) && valor > saldo);

            avisoSaldo.hidden = !(insuficiente && activa && !vencida && !liderando);

            boton.disabled = enviando
                || !activa
                || vencida
                || liderando
                || insuficiente
                || !monto.checkValidity();

            if (enviando) {
                boton.textContent = "Registrando puja…";
            } else if (!activa || vencida) {
                boton.textContent = "Subasta no disponible";
            } else if (liderando) {
                boton.textContent = "Ya estás liderando";
            } else if (insuficiente) {
                boton.textContent = "Saldo insuficiente";
            } else {
                boton.textContent = "Realizar puja";
            }
        }

        function mostrarHistorial(historial) {
            var contenido = document.getElementById(
                "historial-contenido");
            var cantidad = document.getElementById(
                "historial-cantidad");

            if (cantidad) {
                cantidad.textContent = estado.CantidadPujas + " pujas";
            }

            if (!contenido) {
                return;
            }

            contenido.textContent = "";

            if (!historial.length) {
                var vacio = document.createElement("p");
                vacio.className =
                    "text-secondary-ah px-3 py-3 mb-0";
                vacio.textContent = "Todavía no hay pujas.";
                contenido.appendChild(vacio);
                return;
            }

            historial.forEach(function (puja) {
                var fila = document.createElement("div");
                fila.className =
                    "d-flex justify-content-between px-3 py-2 border-bottom";

                var alias = document.createElement("span");
                alias.textContent = puja.Alias
                    + (puja.EsGanadora ? " · Líder" : "");

                var datos = document.createElement("span");
                datos.textContent = formato.format(puja.Monto) + " ";

                var fecha = document.createElement("small");
                fecha.className = "text-secondary-ah";

                var instante = fechaUtc(puja.FechaUtc);
                fecha.textContent = isNaN(instante.getTime())
                    ? ""
                    : fechas.format(instante);

                datos.appendChild(fecha);
                fila.appendChild(alias);
                fila.appendChild(datos);
                contenido.appendChild(fila);
            });
        }

        async function leerJson(url) {
            var respuesta = await fetch(url, {
                credentials: "same-origin",
                cache: "no-store",
                headers: { Accept: "application/json" }
            });

            if (!respuesta.ok || respuesta.redirected) {
                throw new Error("No se pudieron consultar los datos.");
            }

            return respuesta.json();
        }

        async function actualizar() {
            if (consultando) {
                return;
            }

            consultando = true;

            try {
                estado = await leerJson(panel.dataset.estadoUrl);

                document.getElementById("puja-estado").textContent =
                    estado.Estado;
                document.getElementById("puja-precio").textContent =
                    formato.format(estado.PrecioActual);
                document.getElementById("puja-lider").textContent =
                    estado.AliasLider || "Sin pujas";

                mostrarHistorial(estado.Historial || []);

                if (formulario) {
                    var billetera = await leerJson(
                        panel.dataset.saldoUrl);

                    saldo = billetera.SaldoDisponible;
                    saldoElemento.textContent = formato.format(saldo);
                    var headerDisponible = document.getElementById(
                        "header-saldo-disponible");

                    var headerRetenido = document.getElementById(
                        "header-saldo-retenido");

                    if (headerDisponible) {
                        headerDisponible.textContent = formato.format(
                            billetera.SaldoDisponible);
                    }

                    if (headerRetenido) {
                        headerRetenido.textContent = formato.format(
                            billetera.SaldoRetenido);
                    }

                    monto.min = String(estado.PujaMinima);

                    document.getElementById(
                        "puja-minima").textContent =
                        formato.format(estado.PujaMinima);

                    actualizarBoton();
                }
            } catch (error) {
                if (boton) {
                    boton.disabled = true;
                    boton.textContent = "Estado no disponible";
                }

                mostrarMensaje(
                    "No se pudo actualizar la información. "
                    + "Se volverá a intentar automáticamente.",
                    "warning");
            } finally {
                consultando = false;
            }
        }

        if (formulario) {
            monto.addEventListener("input", actualizarBoton);

            formulario.addEventListener("submit", async function (evento) {
                evento.preventDefault();
                actualizarBoton();

                if (boton.disabled || enviando) {
                    return;
                }

                enviando = true;
                actualizarBoton();

                try {
                    var token = formulario.querySelector(
                        'input[name="__RequestVerificationToken"]');

                    var respuesta = await fetch(panel.dataset.pujarUrl, {
                        method: "POST",
                        credentials: "same-origin",
                        headers: {
                            "Content-Type": "application/json",
                            Accept: "application/json",
                            RequestVerificationToken: token.value
                        },
                        body: JSON.stringify({
                            Monto: Number(monto.value)
                        })
                    });

                    var datos = await respuesta.json();

                    if (!respuesta.ok) {
                        mostrarMensaje(
                            datos.Mensaje
                            || "No se pudo registrar la puja.",
                            "warning");
                    } else {
                        mostrarMensaje(
                            datos.Mensaje
                            || "La puja se registró correctamente.",
                            "success");
                    }
                } catch (error) {
                    mostrarMensaje(
                        "No se pudo confirmar el resultado. "
                        + "Verifica el historial antes de volver a pujar.",
                        "warning");
                } finally {
                    enviando = false;
                    await actualizar();
                    actualizarBoton();
                }
            });
        }

        actualizar();

        window.setInterval(function () {
            if (!enviando) {
                actualizar();
            }
        }, 3000);
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", iniciar);
    } else {
        iniciar();
    }
})();