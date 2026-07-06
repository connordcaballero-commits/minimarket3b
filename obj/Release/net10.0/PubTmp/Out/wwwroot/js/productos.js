function abrirModal(id, nombre, codigo, precio, stock) {

    document.getElementById("IdProducto").value = id;
    document.getElementById("Nombre").value = nombre;
    document.getElementById("Codigo").value = codigo;
    document.getElementById("Precio").value = precio;
    document.getElementById("Stock").value = stock;

    document.getElementById("modalEditar").style.display = "block";
}

function cerrarModal() {
    document.getElementById("modalEditar").style.display = "none";
}
function abrirModalEliminar(id, nombre) {

    document.getElementById("IdProductoEliminar").value = id;

    document.getElementById("nombreProductoEliminar")
        .innerText = nombre;

    document.getElementById("modalEliminar")
        .style.display = "block";
}

function cerrarModalEliminar() {

    document.getElementById("modalEliminar")
        .style.display = "none";
}
function abrirModalNuevo() {
    document.getElementById("modalNuevo").style.display = "block";
}

function cerrarModalNuevo() {
    document.getElementById("modalNuevo").style.display = "none";
}