// Validação no navegador com a cultura pt-BR (vírgula como separador decimal)
// O jQuery Validation, por padrão, só aceita ponto. Aqui convertemos o valor digitado antes de validar.
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    // Valor digitado pelo usuário: "1.234,56" -> 1234.56
    function valorDigitado(valor) {
        return parseFloat(String(valor).replace(/\./g, "").replace(",", "."));
    }

    // Limites gerados pelos atributos [Range]: podem vir como "0.01" ou "0,01"
    function limite(valor) {
        return parseFloat(String(valor).replace(",", "."));
    }

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)?(?:,\d+)?$/.test(value);
    };

    $.validator.methods.range = function (value, element, param) {
        var numero = valorDigitado(value);
        return this.optional(element) || (numero >= limite(param[0]) && numero <= limite(param[1]));
    };

    $.validator.methods.min = function (value, element, param) {
        return this.optional(element) || valorDigitado(value) >= limite(param);
    };

    $.validator.methods.max = function (value, element, param) {
        return this.optional(element) || valorDigitado(value) <= limite(param);
    };
})(window.jQuery);