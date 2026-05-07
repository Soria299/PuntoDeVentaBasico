function validarNumero(n) {
    return !isNaN(n) && n > 0;
}

function validarTexto(t) {
    return t.trim() !== "";
}