//$(document).ready(function () {
//    alert("hola");

//    //var button = $(event.relatedTarget);
//    //var id = button.data('id');

//    //var modal = $(this);
//    //modal.find('#id').val(id);

//     //var modalEditar = document.getElementById('modalEditar');
//     //modalEditar.addEventListener('show.bs.modal', function (event) {
//     //    var button = event.relatedTarget;
//     //    var agenteId = button.getAttribute('data-id');
//     //    var modalIdInput = modalEditar.querySelector('#modal-id');
//     //    modalIdInput.value = agenteId;
//     //});
//});

$(document).ready(function () {

    console.log("hola mundo");

    console.log(showModal);

    if (showModal === "True") {
        console.log("showing modal");
        $('#modalConsulta').modal('show');
    } else {
        console.log("not showing");
    }

    var modalEditar = document.getElementById('modalEditar');


    modalEditar.addEventListener('show.bs.modal', function (event) {
        var button = event.relatedTarget;
        var agenteId = button.getAttribute('data-id');
        var nombreId = button.getAttribute('data-nombre');
        var cedulaId = button.getAttribute('data-cedula');
        var estatusId = button.getAttribute('data-estatus');
        var tipoId = button.getAttribute('data-tipo');

        var modalIdInput = modalEditar.querySelector('#modal-id');
        modalIdInput.value = agenteId;

        var modelNameInput = modalEditar.querySelector('#modal-nombre');
        modelNameInput.value = nombreId;

        var modelCedInput = modalEditar.querySelector('#modal-cedula');
        modelCedInput.value = cedulaId;

        var modelEstatusInput = modalEditar.querySelector('#modal-estatus');
        modelEstatusInput.value = estatusId;

        var modelTipoInput = modalEditar.querySelector('#modal-tipo')
        modelTipoInput.value = tipoId;

        console.log("oalsdkfasdlanksdnkl");

        console.log(showModal);
        if (showModal == true) {
            $('#modalConsulta').modal('show');
        }
    });
})