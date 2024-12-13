function validate() {
    let pass = document.getElementById("registerPassword").value;
    let r_pass = document.getElementById("registerConfirmPassword").value;
    if (pass != r_pass) {
        document.getElementById("message").innerText = "Password does not matched";
        document.querySelector('#register').disabled = true;
    } else {
        document.getElementById("message").innerText = "";
        document.querySelector('#register').disabled = false;
    }
}
