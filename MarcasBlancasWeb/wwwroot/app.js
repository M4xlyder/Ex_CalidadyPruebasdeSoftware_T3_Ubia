const botonesFiltro =
    document.querySelectorAll("[data-filtro]");

const tarjetas =
    document.querySelectorAll("[data-categoria]");

const formulario =
    document.getElementById("formularioAhorro");

const resultado =
    document.getElementById("resultado");

botonesFiltro.forEach((boton) => {
    boton.addEventListener("click", () => {
        const filtro = boton.dataset.filtro;

        tarjetas.forEach((tarjeta) => {
            const categoria =
                tarjeta.dataset.categoria;

            const mostrar =
                filtro === "todas" ||
                categoria === filtro;

            tarjeta.classList.toggle(
                "oculto",
                !mostrar
            );
        });
    });
});

formulario.addEventListener(
    "submit",
    async (evento) => {
        evento.preventDefault();

        const precio = Number(
            document.getElementById("precio").value
        );

        const porcentaje = Number(
            document.getElementById("porcentaje").value
        );

        if (!Number.isFinite(precio) || precio <= 0) {
            resultado.className =
                "resultado resultado-error";

            resultado.textContent =
                "Ingrese un precio válido mayor que cero.";

            return;
        }

        try {
            const respuesta = await fetch(
                `/api/ahorro?precio=${precio}&porcentaje=${porcentaje}`
            );

            const datos = await respuesta.json();

            if (!respuesta.ok) {
                throw new Error(
                    datos.mensaje ||
                    "No se pudo realizar el cálculo."
                );
            }

            resultado.className = "resultado";

            resultado.innerHTML = `
                <strong>Resultado de la comparación</strong>
                <br>
                Precio original:
                S/ ${datos.precioOriginal.toFixed(2)}
                <br>
                Porcentaje de ahorro:
                ${datos.porcentaje} %
                <br>
                Ahorro estimado:
                S/ ${datos.ahorro.toFixed(2)}
                <br>
                Precio estimado de marca blanca:
                S/ ${datos.precioFinal.toFixed(2)}
            `;
        } catch (error) {
            resultado.className =
                "resultado resultado-error";

            resultado.textContent =
                error.message;
        }
    }
);

formulario.addEventListener(
    "reset",
    () => {
        resultado.className = "resultado";

        resultado.textContent =
            "Ingresa un precio para realizar la comparación.";
    }
);