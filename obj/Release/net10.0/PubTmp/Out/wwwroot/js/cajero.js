let total = 0;
let carrito = [];

document.addEventListener("DOMContentLoaded", function () {
    document.querySelector(".busqueda").addEventListener("input", function () {
        let texto = this.value.toLowerCase();

        document.querySelectorAll(".producto-card").forEach(card => {
            let nombre = card.dataset.nombre.toLowerCase();

            if (nombre.includes(texto)) {
                card.style.display = "block";
            } else {
                card.style.display = "none";
            }
        });
    });

    document.querySelectorAll(".producto-card").forEach(card => {
        card.addEventListener("click", function () {
            let nombre = this.dataset.nombre;
            let precio = parseFloat(this.dataset.precio);

            agregarCarrito(nombre, precio);
        });
    });

});

function agregarCarrito(nombre, precio) {

    let productoExistente = carrito.find(p => p.nombre === nombre);

    if (productoExistente) {
        productoExistente.cantidad++;
    } else {
        carrito.push({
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