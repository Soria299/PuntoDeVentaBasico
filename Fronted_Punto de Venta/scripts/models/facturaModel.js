let factura = [];

function agregarProductoModel(p, cantidad) {

    let existe = factura.find(x => x.id === p.id);

    let cantidadActual = existe ? existe.cantidad : 0;

    // VALIDAR STOCK
    if (cantidadActual + cantidad > p.stock) {
        alert(`Stock insuficiente. Solo hay ${p.stock} unidades.`);
        return false;
    }

    if (existe) {
        existe.cantidad += cantidad;
    } else {
        factura.push({
            id: p.id,
            nombre: p.nombre,
            precio: p.precio,
            cantidad: cantidad,
            stock: p.stock // 🔥 IMPORTANTE guardar stock
        });
    }

    return true;
}

function calcularTotal(iva) {
    let subtotal = 0;

    factura.forEach(p => {
        subtotal += p.precio * p.cantidad;
    });

    return subtotal + (subtotal * iva / 100);
}