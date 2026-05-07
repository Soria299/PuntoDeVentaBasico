const API = "https://localhost:7219/api";

// ======================
// PRODUCTOS
// ======================
async function buscarProductos(filtro = "") {
    try {
        validarInput(filtro);

        let url = `${API}/productos`;
        if (filtro) {
            url += `/buscar?filtro=${encodeURIComponent(filtro)}`;
        }

        const res = await fetch(url);

        if (!res.ok) {
            throw new Error(`Error productos: ${res.status}`);
        }

        return await res.json();

    } catch (error) {
        console.error("buscarProductos:", error.message);
        return [];
    }
}


// ======================
// CLIENTES
// ======================
async function buscarClientes(filtro = "") {
    try {
        validarInput(filtro);

        let url = `${API}/clientes`;
        if (filtro) {
            url += `/buscar?filtro=${encodeURIComponent(filtro)}`;
        }

        const res = await fetch(url);

        if (!res.ok) {
            throw new Error(`Error clientes: ${res.status}`);
        }

        return await res.json();

    } catch (error) {
        console.error("buscarClientes:", error.message);
        return [];
    }
}

// ======================
// GUARDAR CLIENTE
// ======================

async function guardarCliente(cliente) {
    const res = await fetch(`${API}/clientes`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(cliente)
    });

    if (!res.ok) {
        const msg = await res.text();
        throw new Error(msg || "Error al crear cliente");
    }

    return await res.json();
}

// ======================
// ACTUALIZAR CLIENTE
// ======================
async function actualizarCliente(cliente) {
    try {
        const res = await fetch(`${API}/clientes/${cliente.id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(cliente)
        });

        if (!res.ok) {
            const msg = await res.text();
            throw new Error(msg || "Error al actualizar cliente");
        }

        return await res.json();

    } catch (error) {
        console.error("actualizarCliente:", error.message);
        throw error;
    }
}

// ======================
// ELIMINAR CLIENTE
// ======================
async function borrarCliente(id) {
    try {
        const res = await fetch(`${API}/clientes/${id}`, {
            method: "DELETE"
        });

        if (!res.ok) {
            const msg = await res.text();
            throw new Error(msg || "Error al eliminar cliente");
        }

        return true;

    } catch (error) {
        console.error("borrarCliente:", error.message);
        throw error;
    }
}

// ======================
// FACTURAS
// ======================
async function crearFactura(factura) {
    try {
        const res = await fetch(`${API}/factura`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(factura)
        });

        if (!res.ok) {
            const msg = await res.text();
            throw new Error(msg || "Error al crear factura");
        }

        return await res.json();

    } catch (error) {
        console.error("crearFactura:", error.message);
        throw error;
    }
}


async function getFacturas() {
    try {
        const res = await fetch(`${API}/factura`);

        if (!res.ok) {
            throw new Error("Error al obtener facturas");
        }

        return await res.json();

    } catch (error) {
        console.error("getFacturas:", error.message);
        return [];
    }
}


async function getFacturaById(id) {
    try {
        const res = await fetch(`${API}/factura/${id}`);

        if (!res.ok) {
            throw new Error("Factura no encontrada");
        }

        return await res.json();

    } catch (error) {
        console.error("getFacturaById:", error.message);
        return null;
    }
}


async function buscarFacturas(filtro = "") {
    try {
        validarInput(filtro);

        const res = await fetch(
            `${API}/factura/buscar?filtro=${encodeURIComponent(filtro)}`
        );

        if (!res.ok) {
            throw new Error(`Error facturas: ${res.status}`);
        }

        return await res.json();

    } catch (error) {
        console.error("buscarFacturas:", error.message);
        return [];
    }
}


// =================
// VALIDACIÓN FRONT 
// =================
function validarInput(texto) {
    if (!texto) return;

    // ✔ ahora permite tildes y ñ
    const regex = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$/;

    if (!regex.test(texto)) {
        throw new Error("Solo letras, números, espacios y tildes");
    }
}