// ==========================
// VARIABLES GLOBALES
// ==========================
let carrito = [];
let clienteSeleccionado = null;
let clienteEditando = null;

// ==========================
// UTILIDADES
// ==========================
function debounce(func, delay = 300) {
    let timer;
    return function (...args) {
        clearTimeout(timer);
        timer = setTimeout(() => func.apply(this, args), delay);
    };
}

// ==========================
// 	   CLIENTES
// ==========================

// ----------------------
// LISTAR + BUSCAR
// ----------------------
async function cargarClientesMain() {

    const filtro = document.getElementById("buscarClienteMain").value.toLowerCase();
    const tipo = document.getElementById("tipoBusquedaCliente").value;

    const lista = await buscarClientes("");

    const tbody = document.getElementById("tablaClientesMain");
    tbody.innerHTML = "";

    const filtrados = lista.filter(c => {
        const valor = (c[tipo] ?? "").toString().toLowerCase();
        return valor.includes(filtro);
    });

    if (!filtrados.length) {
        tbody.innerHTML = `<tr><td colspan="7">Sin resultados</td></tr>`;
        return;
    }

    filtrados.forEach(c => {
        const tr = document.createElement("tr");

        tr.innerHTML = `
    <td>${c.id}</td>
    <td>${c.nombre}</td>
    <td>${c.apellido}</td>
    <td>${c.telefono}</td>
    <td>${c.direccion}</td>
    <td>${c.correo}</td>
    <td style="display:flex; gap:6px;">
        <button class="btn btn-orange btn-sm" onclick='editarCliente(${JSON.stringify(c).replace(/'/g, "&#39;")})'>Editar</button>
        <button class="btn btn-red btn-sm" onclick="eliminarCliente(${c.id})">Eliminar</button>
    </td>
`;

        tbody.appendChild(tr);
    });
}

// ----------------------
// CREAR CLIENTE
// ----------------------
async function crearCliente() {

    const cliente = {
        nombre: document.getElementById("newNombre").value,
        apellido: document.getElementById("newApellido").value,
        telefono: document.getElementById("newTelefono").value,
        direccion: document.getElementById("newDireccion").value,
        correo: document.getElementById("newCorreo").value
    };

    try {
        await guardarCliente(cliente);
        cerrarModal("modalNuevoCliente");
        cargarClientesMain();
    } catch (e) {
        alert("Error al crear cliente");
    }
}

// ----------------------
// EDITAR
// ----------------------
function editarCliente(c) {

    clienteEditando = c;

    document.getElementById("editNombre").value = c.nombre;
    document.getElementById("editApellido").value = c.apellido;
    document.getElementById("editTelefono").value = c.telefono;
    document.getElementById("editDireccion").value = c.direccion;
    document.getElementById("editCorreo").value = c.correo;

    abrirModal("modalEditarCliente");
}

// ----------------------
// ACTUALIZAR
// ----------------------
async function guardarEdicionCliente() {

    const cliente = {
        id: clienteEditando.id,
        nombre: document.getElementById("editNombre").value,
        apellido: document.getElementById("editApellido").value,
        telefono: document.getElementById("editTelefono").value,
        direccion: document.getElementById("editDireccion").value,
        correo: document.getElementById("editCorreo").value
    };

    try {
        await actualizarCliente(cliente);
        cerrarModal("modalEditarCliente");
        cargarClientesMain();
    } catch (e) {
        console.error(e);
        alert("Error al actualizar: " + e.message);
    }
}

// ----------------------
// ELIMINAR
// ----------------------
async function eliminarCliente(id) {

    if (!confirm("¿Eliminar cliente?")) return;

    try {
        await borrarCliente(id);
        cargarClientesMain();
    } catch (e) {
        alert("Error al eliminar");
    }
}

// ----------------------
// SELECCIONAR CLIENTE
// ----------------------
function seleccionarCliente(c) {

    clienteSeleccionado = c;

    document.getElementById('clienteId').textContent = c.id ?? '';
    document.getElementById('clienteNombre').textContent = c.nombre ?? '';
    document.getElementById('clienteApellido').textContent = c.apellido ?? '';
    document.getElementById('clienteTelefono').textContent = c.telefono ?? '';
    document.getElementById('clienteDireccion').textContent = c.direccion ?? '';
    document.getElementById('clienteCorreo').textContent = c.correo ?? '';

    cerrarModal('modalCliente');
}


// ==========================
// 	  PRODUCTOS
// ==========================

async function cargarProductos() {

    const filtro = document.getElementById("buscar").value;
    const productos = await buscarProductos(filtro);

    const tbody = document.querySelector("#tablaProductos tbody");
    tbody.innerHTML = "";

    if (!productos.length) {
        tbody.innerHTML = `<tr><td colspan="5">Sin resultados</td></tr>`;
        return;
    }

    productos.forEach(p => {

        const tr = document.createElement("tr");

        tr.innerHTML = `
            <td>${p.id}</td>
            <td>${p.nombre}</td>
            <td>${p.precio}</td>
            <td>${p.stock}</td>
            <td><input type="number" min="1" value="1" id="cant-${p.id}"></td>
            <td>
                <button onclick="agregarProductoDesdeInput(${p.id}, '${p.nombre}', ${p.precio}, ${p.stock})">
                    Agregar
                </button>
            </td>
        `;

        tbody.appendChild(tr);
    });
}

// ----------------------
// AGREGAR PRODUCTO
// ----------------------
function agregarProducto(p, cantidad = 1) {

    const existente = carrito.find(x => x.productoId === p.id);

    if (existente) {
        existente.cantidad += cantidad;
    } else {
        carrito.push({
            productoId: p.id,
            nombre: p.nombre,
            precio: p.precio,
            cantidad
        });
    }

    pintarFactura();
}

function agregarProductoDesdeInput(id, nombre, precio, stock) {

    const input = document.getElementById(`cant-${id}`);
    const cantidad = parseInt(input.value);

    if (!cantidad || cantidad <= 0) return;

    agregarProducto({ id, nombre, precio, stock }, cantidad);
}


// ==========================
// 	    FACTURA
// ==========================

function pintarFactura() {

    const tbody = document.getElementById("detalleFactura");
    tbody.innerHTML = "";

    let subtotal = 0;

    carrito.forEach(p => {

        const total = p.precio * p.cantidad;
        subtotal += total;

        tbody.innerHTML += `
            <tr>
                <td>${p.productoId}</td>
                <td>${p.nombre}</td>
                <td>${p.precio}</td>
                <td>${p.cantidad}</td>
                <td>${total}</td>
            </tr>
        `;
    });

    document.getElementById("sub").textContent = subtotal;
}

// ----------------------
// GENERAR FACTURA
// ----------------------
async function generarFactura() {

    if (!clienteSeleccionado) {
        alert("Seleccione cliente");
        return;
    }

    if (carrito.length === 0) {
        alert("Agregue productos");
        return;
    }

    const factura = {
        clienteId: clienteSeleccionado.id,
        detalle: carrito
    };

    try {
        await crearFactura(factura);

        carrito = [];
        clienteSeleccionado = null;

        pintarFactura();

    } catch (e) {
        alert("Error al generar factura");
    }
}


// ==========================
// 	    MODALES
// ==========================
function abrirModal(id) {
    document.getElementById(id).classList.add('open');
}

function cerrarModal(id) {
    document.getElementById(id).classList.remove('open');
}


// ==========================
// 	    EVENTOS
// ==========================
document.addEventListener("DOMContentLoaded", () => {

    // CLIENTES
    const inputMain = document.getElementById("buscarClienteMain");
    const tipoMain = document.getElementById("tipoBusquedaCliente");

    if (inputMain) inputMain.addEventListener("input", debounce(cargarClientesMain));
    if (tipoMain) tipoMain.addEventListener("change", cargarClientesMain);

    // PRODUCTOS
    const inputProd = document.getElementById("buscar");
    const btnProd = document.getElementById("btnBuscar");

    if (inputProd) inputProd.addEventListener("input", debounce(cargarProductos));
    if (btnProd) btnProd.addEventListener("click", cargarProductos);

    // FACTURA
    const btnGenerar = document.getElementById("btnGenerar");
    if (btnGenerar) btnGenerar.addEventListener("click", generarFactura);

    // INICIAL
    cargarClientesMain();
});