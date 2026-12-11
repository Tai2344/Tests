(function ($) {
    if (!$.validator || !$.validator.unobtrusive) {
        return;
    }

    $.validator.addMethod("mayoroigualque", function (value, element, param) {
        if (this.optional(element) || value === "" || value === null || value === undefined) {
            return true;
        }

        var $form = $(element.form);
        var nombreCampo = element.name || "";
        var ultimoPunto = nombreCampo.lastIndexOf(".");
        var prefijo = ultimoPunto >= 0 ? nombreCampo.substring(0, ultimoPunto + 1) : "";

        var $otro = $form.find("[name='" + prefijo + param + "']");
        if ($otro.length === 0) {
            $otro = $("#" + param);
        }

        if ($otro.length === 0) {
            return true;
        }

        var valorOtro = $otro.val();
        if (valorOtro === "" || valorOtro === null || valorOtro === undefined) {
            return true;
        }

        var numeroActual = parseFloat(value);
        var numeroOtro = parseFloat(valorOtro);

        if (isNaN(numeroActual) || isNaN(numeroOtro)) {
            return true;
        }

        return numeroActual >= numeroOtro;
    });

    $.validator.unobtrusive.adapters.addSingleVal("mayoroigualque", "otro");

    $(function () {
        $("[data-val-mayoroigualque-otro]").each(function () {
            var $dependiente = $(this);
            var nombreOtro = $dependiente.attr("data-val-mayoroigualque-otro");
            var $form = $dependiente.closest("form");
            var $otro = $form.find("[name='" + nombreOtro + "']");

            if ($otro.length === 0) {
                $otro = $("#" + nombreOtro);
            }

            $otro.on("input change", function () {
                if ($dependiente.val() !== "") {
                    $dependiente.valid();
                }
            });
        });
    });
})(jQuery);