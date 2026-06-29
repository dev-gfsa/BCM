//====================== Confirm delete function ===================
function confirmDelete(event, url) {
    try {
        event.preventDefault(); // prevent the link from navigating to its href
        console.log("===== event:", event.target)
        if (confirm("Are you sure you want to delete this item?")) {
            // if the user clicks "OK" in the confirmation dialog, navigate to the delete page
            window.location.href = url;
            // window.location.href = event.target.href;
        }
    } catch (error) {
        if (error instanceof TypeError) {
            console.log("!!! A TypeError occurred:", error.message);
        } else if (error instanceof ReferenceError) {
            console.log("!!! A ReferenceError occurred:", error.message);
        } else {
            console.log("!!! An error occurred:", error.message);
        }
    }
}


//======================  Send form by its Id and Url function ===================
function submitForm(formId, url) {
    var form = document.getElementById(formId);
    //form.url= '/'+ controller+ '/' + action;
    form.action = url;
    //form.controller = controller;
    form.submit();
}


// ====================== this code to change the selected item of select input =========================
$('#but-to-change-value-test').click(function () {
    $('#SelectListId-test').val('1').change();
});