$(document).ready(function () {

    function actualizarUrgenciaYTarifa() {
        var peso = parseFloat($('#Peso').val()) || 0;
        var urgente = $('#esUrgencia').is(':checked');
        var total = 15000;

        if (peso >= 10 && peso <= 25) {
            total = total * 1.20;
        } else if (peso > 25) {
            total = total * 1.40;
        }

        if (urgente) {
            total += 8000;
            $('#bloqueUrgencia').removeClass('oculto');
            $('#comentarioUrgencia').prop('required', true);
        } else {
            $('#bloqueUrgencia').addClass('oculto');
            $('#comentarioUrgencia').prop('required', false);
        }

        $('#montoEstimado').text(total);
    }

    $('#Peso, #esUrgencia').on('input change', actualizarUrgenciaYTarifa);

    $('#motivoConsulta').change(function () {
        var motivo = $(this).val();
        var img = "";
        var texto = "";

        if (motivo === "piel") {
            img = "/images/dermatologia.jpg";
            texto = "Derivación: Dra. Laura Gómez (Dermatología) - Tel: 11-4589-2210";
        } else if (motivo === "huesos") {
            img = "/images/traumatologia.jpg";
            texto = "Derivación: Dr. Martín Pereyra (Traumatología) - Tel: 11-6321-8894";
        } else if (motivo === "digestivo") {
            img = "/images/gastroenterologia.jpg";
            texto = "Derivación: Dra. Sofía Méndez (Gastroenterología) - Tel: 11-5092-3341";
        } else if (motivo === "general") {
            img = "/images/clinica.jpg";
            texto = "Derivación: Dr. Carlos Ruiz (Clínica General) - Tel: 11-3948-7712";
        }

        if (motivo !== "") {
            $('#imgEspecialista').attr('src', img);
            $('#textoEspecialista').text(texto);
            $('#previewEspecialista').removeClass('oculto');
        } else {
            $('#previewEspecialista').addClass('oculto');
        }
    });

});