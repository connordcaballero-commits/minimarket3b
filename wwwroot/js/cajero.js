let total = 0;
let carrito = [];
let metodoPagoSeleccionado = null;
let categoriaActual = "todos";
let slideActual = 0;

document.addEventListener("DOMContentLoaded", function () {

    document.querySelector(".busqueda").addEventListener("input", function () {
        filtrarProductos();
    });

    document.querySelectorAll(".producto-card").forEach(card => {
        card.addEventListener("click", function () {

            let idProducto = parseInt(this.dataset.id);
            let nombre = this.dataset.nombre;
            let precio = parseFloat(this.dataset.precio);

            agregarCarrito(idProducto, nombre, precio);

        });
    });

    document.querySelectorAll(".categoria-btn").forEach(btn => {
        btn.addEventListener("click", function () {

            document.querySelectorAll(".categoria-btn").forEach(b => b.classList.remove("active"));
            this.classList.add("active");

            categoriaActual = this.dataset.categoria;

            filtrarProductos();
        });
    });

    iniciarCarrusel();

});

function iniciarCarrusel() {

    const imagenes = document.querySelectorAll(".banner-img");
    const puntos = document.querySelectorAll(".dot");

    if (imagenes.length === 0) return;

    function mostrarSlide(index) {
        imagenes.forEach(img => img.classList.remove("active"));
        puntos.forEach(dot => dot.classList.remove("active"));

        imagenes[index].classList.add("active");
        puntos[index].classList.add("active");

        slideActual = index;
    }

    setInterval(() => {
        let siguiente = (slideActual + 1) % imagenes.length;
        mostrarSlide(siguiente);
    }, 3000);

    puntos.forEach(dot => {
        dot.addEventListener("click", function () {
            mostrarSlide(parseInt(this.dataset.slide));
        });
    });
}

function filtrarProductos() {

    let texto = document.querySelector(".busqueda").value.toLowerCase();

    document.querySelectorAll(".producto-card").forEach(card => {

        let nombre = card.dataset.nombre.toLowerCase();
        let categoria = card.dataset.categoria;

        let coincideTexto = nombre.includes(texto);
        let coincideCategoria = categoriaActual === "todos" || categoria === categoriaActual;

        if (coincideTexto && coincideCategoria) {
            card.style.display = "block";
        } else {
            card.style.display = "none";
        }
    });
}

function agregarCarrito(idProducto, nombre, precio) {

    let productoExistente =
        carrito.find(p => p.idProducto === idProducto);
    if (productoExistente) {
        productoExistente.cantidad++;
    } else {
        carrito.push({
            idProducto: idProducto,
            nombre: nombre,
            precio: precio,
            cantidad: 1
        });
    }
    actualizarCarrito();
}

function actualizarCarrito() {
    let lista = document.getElementById("listaCarrito");
    lista.innerHTML = "";

    total = 0;

    carrito.forEach((producto, index) => {
        total += producto.precio * producto.cantidad;

        lista.innerHTML += `
                <div class="item-carrito">
                    <div>
                        <strong>${producto.nombre}</strong><br>
                        <span>S/${producto.precio.toFixed(2)} c/u</span>
                    </div>

                    <div class="acciones">
                        <span class="cantidad">${producto.cantidad}</span>

                        <button class="eliminar" onclick="eliminarProducto(${index})">
                            🗑
                        </button>
                    </div>
                </div>
            `;
    });

    document.getElementById("total").innerText = "S/" + total.toFixed(2);
    document.getElementById("totalTarjeta").innerText = "S/" + total.toFixed(2);
    calcularVuelto();
}

function eliminarProducto(index) {

    if (carrito[index].cantidad > 1) {

        carrito[index].cantidad--;

    } else {

        carrito.splice(index, 1);

    }

    actualizarCarrito();
}
function calcularVuelto() {

    let recibido = parseFloat(document.getElementById("recibido").value) || 0;

    let vuelto = recibido - total;

    if (vuelto < 0) {
        document.getElementById("vuelto").innerText = "Sin saldo";
    } else {
        document.getElementById("vuelto").innerText = "S/" + vuelto.toFixed(2);
    }


}
function seleccionarMetodoPago(metodo) {

    metodoPagoSeleccionado = metodo;

    document.querySelectorAll(".pago").forEach(btn => {
        btn.classList.remove("pago-activo");
    });
    document.querySelector(`.pago[data-metodo="${metodo}"]`).classList.add("pago-activo");

    if (metodo === "Efectivo") {
        document.getElementById("panelPago").style.display = "block";
        document.getElementById("panelPagoTarjeta").style.display = "none";
    } else if (metodo === "Tarjeta") {
        document.getElementById("panelPagoTarjeta").style.display = "block";
        document.getElementById("panelPago").style.display = "none";
    }
}
function registrarVenta() {

    if (carrito.length === 0) {
        alert("El carrito está vacío");
        return;
    }

    if (!metodoPagoSeleccionado) {
        alert("Selecciona un método de pago");
        return;
    }

    if (metodoPagoSeleccionado === "Tarjeta") {
        let nroTarjeta = document.getElementById("nroTarjeta").value.trim();
        if (nroTarjeta === "") {
            alert("Ingresa el número de tarjeta");
            return;
        }
    }

    fetch('/Venta/RegistrarVenta', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            total: total,
            metodoPago: metodoPagoSeleccionado,
            carrito: carrito
        })
    })
        .then(response => response.json())
        .then(data => {

            if (data.success) {

                alert("Venta registrada correctamente");

                if (data.pdfBase64) {
                    const byteCharacters = atob(data.pdfBase64);
                    const byteNumbers = new Array(byteCharacters.length);
                    for (let i = 0; i < byteCharacters.length; i++) {
                        byteNumbers[i] = byteCharacters.charCodeAt(i);
                    }
                    const byteArray = new Uint8Array(byteNumbers);
                    const blob = new Blob([byteArray], { type: 'application/pdf' });
                    const url = URL.createObjectURL(blob);

                    const link = document.createElement('a');
                    link.href = url;
                    link.download = data.nombreArchivo;
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                    URL.revokeObjectURL(url);
                }

                carrito = [];
                total = 0;
                metodoPagoSeleccionado = null;

                document.getElementById("recibido").value = "";
                document.getElementById("nroTarjeta").value = "";

                actualizarCarrito();

                document.getElementById("vuelto").innerText = "S/0.00";

                document.getElementById("panelPago").style.display = "none";
                document.getElementById("panelPagoTarjeta").style.display = "none";

                document.querySelectorAll(".pago").forEach(btn => {
                    btn.classList.remove("pago-activo");
                });
            }
        })
        .catch(error => {
            console.error(error);
            alert("Error al registrar la venta");
        });
}