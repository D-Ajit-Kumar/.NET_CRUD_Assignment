function validateForm(){
    const name = document.getElementById("Name").value.trim();
    const email = document.getElementById("Email").value.trim();
    const message = document.getElementById("Message").value.trim();

    const namergx = /^[A-Za-z\s]+$/;
    const eamilrgx = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!name || !namergx.test(name)) {
        alert("please enter a name with validation");
        return false;
    }
    if (!email || !emailrgx.test(email)) {
        alert("please enter a valid emial address");
        return false;
    }
    if (!message) {
        alert("Message cannot be empty.");
        return false;
    }
    return true;
}