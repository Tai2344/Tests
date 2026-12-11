(function() {
    "use strict";

    var contenedor = document.getElementById("items-container");

    if (!contenedor) {
        return;
    }

    var apiUrl = contenedor.getAttribute("data-api-url");
    var editUrl = contenedor.getAttribute("data-edit-url");
    var subastaUrl = contenedor.getAttribute("data-subasta-url");

    var tokenInput = document.querySelector(
        'input[name="__RequestVerificationToken"]'
    );

    var token = tokenInput ? tokenInput.value : "";

    var cargando = document.getElementById("cargando-items");
    var sinItems = document.getElementById("sin-items");
    var mensaje = document.getElementById("mensaje-items");

    function mostrarMensaje(texto, tipo) {
        mensaje.innerHTML = "";

        var alerta = document.createElement("div");
        alerta.className = "alert alert-" + tipo;
        alerta.textContent = texto;

        mensaje.appendChild(alerta);
    }

    function crearElemento(tag, clase, texto) {
        var elemento = document.createElement(tag);

        if (clase) {
            elemento.className = clase;
        }

        if (texto !== undefined && texto !== null) {
            elemento.textContent = texto;
        }

        return elemento;
    }

    function obtenerPropiedad(objeto, camelCase, pascalCase) {
        if (objeto[camelCase] !== undefined) {
            return objeto[camelCase];
        }

        return objeto[pascalCase];
    }

    function crearTarjeta(item) {
        var id = obtenerPropiedad(item, "id", "Id");
        var nombre = obtenerPropiedad(item, "nombre", "Nombre");
        var juego = obtenerPropiedad(item, "juegoNombre", "JuegoNombre");
        var rareza = obtenerPropiedad(item, "rarezaNombre", "RarezaNombre");
        var estado = obtenerPropiedad(item, "estado", "Estado");
        var descripcion = obtenerPropiedad(item, "descripcion", "Descripcion");
        var imagen = obtenerPropiedad(item, "imagenRuta", "ImagenRuta");
        var puedeEditar = obtenerPropiedad(item, "puedeEditar", "PuedeEditar");
        var puedeEliminar = obtenerPropiedad(item, "puedeEliminar", "PuedeEliminar");
        var atributos = obtenerPropiedad(item, "atributos", "Atributos") || [];

        var columna = crearElemento("div", "col-md-6 col-lg-4");
        var tarjeta = crearElemento("div", "card h-100 overflow-hidden");

        if (imagen) {
            var img = document.createElement("img");
            img.src = imagen;
            img.alt = nombre || "Ítem";
            img.className = "w-100";
            img.style.height = "200px";
            img.style.objectFit = "cover";
            tarjeta.appendChild(img);
        } else {
            var placeholder = crearElemento(
                "div",
                "ah-img-placeholder text-center py-5",
                "Sin imagen"
            );

            placeholder.style.height = "200px";
            tarjeta.appendChild(placeholder);
        }

        var cuerpo = crearElemento("div", "card-body d-flex flex-column");

        cuerpo.appendChild(
            crearElemento("div", "text-secondary-ah small", juego || "")
        );

        cuerpo.appendChild(
            crearElemento("h2", "h6 mt-1 mb-2", nombre || "Sin nombre")
        );

        var etiquetas = crearElemento("div", "d-flex flex-wrap gap-2 mb-3");

        etiquetas.appendChild(
            crearElemento("span", "badge bg-secondary", rareza || "Sin rareza")
        );

        etiquetas.appendChild(
            crearElemento("span", "badge bg-info text-dark", estado || "Sin estado")
        );

        cuerpo.appendChild(etiquetas);

        if (descripcion) {
            cuerpo.appendChild(
                crearElemento("p", "text-secondary-ah small mb-3", descripcion)
            );
        }

        if (atributos.length > 0) {
            var listaAtributos = crearElemento(
                "div",
                "d-flex flex-wrap gap-1 mb-3"
            );

            atributos.forEach(function(atributo) {
                var clave = obtenerPropiedad(atributo, "clave", "Clave");
                var valor = obtenerPropiedad(atributo, "valor", "Valor");

                listaAtributos.appendChild(
                    crearElemento(
                        "span",
                        "surface px-2 py-1 small",
                        (clave || "") + ": " + (valor || "")
                    )
                );
            });

            cuerpo.appendChild(listaAtributos);
        }

        var acciones = crearElemento(
            "div",
            "d-flex flex-wrap gap-2 mt-auto pt-2"
        );

        if (puedeEditar) {
            var urlEditar = editUrl.replace(/0$/, id);

            var botonEditar = crearElemento(
                "a",
                "btn btn-sm btn-outline-secondary",
                "Editar"
            );

            botonEditar.href = urlEditar;
            acciones.appendChild(botonEditar);

            var urlSubasta = subastaUrl.replace(/0$/, id);

            var botonSubasta = crearElemento(
                "a",
                "btn btn-sm btn-primary",
                "Crear subasta"
            );

            botonSubasta.href = urlSubasta;
            acciones.appendChild(botonSubasta);
        } else {
            var editarDeshabilitado = crearElemento(
                "button",
                "btn btn-sm btn-outline-secondary",
                "Editar"
            );

            editarDeshabilitado.disabled = true;
            acciones.appendChild(editarDeshabilitado);
        }

        if (puedeEliminar) {
            var botonEliminar = crearElemento(
                "button",
                "btn btn-sm btn-outline-danger",
                "Eliminar"
            );

            botonEliminar.type = "button";

            botonEliminar.addEventListener("click", function() {
                eliminarItem(id);
            });

            acciones.appendChild(botonEliminar);
        }

        cuerpo.appendChild(acciones);
        tarjeta.appendChild(cuerpo);
        columna.appendChild(tarjeta);

        return columna;
    }

    function cargarItems() {
        cargando.style.display = "block";
        sinItems.style.display = "none";
        contenedor.innerHTML = "";

        fetch(apiUrl, {
            method: "GET",
            credentials: "same-origin",
            headers: {
                "Accept": "application/json"
            }
        })
            .then(function(respuesta) {
                if (!respuesta.ok) {
                    throw new Error("No fue posible cargar los ítems.");
                }

                return respuesta.json();
            })
            .then(function(items) {
                cargando.style.display = "none";

                if (!items || items.length === 0) {
                    sinItems.style.display = "block";
                    return;
                }

                var fila = crearElemento("div", "row g-3");

                items.forEach(function(item) {
                    fila.appendChild(crearTarjeta(item));
                });

                contenedor.appendChild(fila);
            })
            .catch(function(error) {
                cargando.style.display = "none";
                mostrarMensaje(error.message, "danger");
            });
    }

    function eliminarItem(id) {
        if (!confirm("¿Seguro que deseas eliminar este ítem?")) {
            return;
        }

        fetch(apiUrl + "/" + id, {
            method: "DELETE",
            credentials: "same-origin",
            headers: {
                "RequestVerificationToken": token,
                "Accept": "application/json"
            }
        })
            .then(function(respuesta) {
                if (!respuesta.ok) {
                    return respuesta.json().then(function(datos) {
                        throw new Error(
                            datos.mensaje || "No fue posible eliminar el ítem."
                        );
                    });
                }

                return respuesta.json();
            })
            .then(function(datos) {
                mostrarMensaje(
                    datos.mensaje || "Ítem eliminado correctamente.",
                    "success"
                );

                cargarItems();
            })
            .catch(function(error) {
                mostrarMensaje(error.message, "danger");
            });
    }

    cargarItems();
})();