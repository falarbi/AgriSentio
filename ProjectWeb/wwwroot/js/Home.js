// Show the modal dynamically when "Get Started" is clicked
function showAuthModal(tab) {
    const modal = document.getElementById('authModal');

    let url = tab === 'login' ? '/User/_LoginPartial' : '/User/_RegisterPartial';

    fetch(url)
        .then(response => response.text())
        .then(html => {
            modal.innerHTML = html;
            modal.style.display = 'block';
        });
}

function closeAuthModal() {
    const modal = document.getElementById('authModal');
    modal.style.display = 'none';
}


function showAuthModal() {
    const modal = document.getElementById("authModal");
    if (modal) modal.style.display = "block";
}

// Close modal
function closeAuthModal() {
    const modal = document.getElementById("authModal");
    if (modal) modal.style.display = "none";
}

// Switch tabs inside modal
function showTab(tabName) {
    const loginTab = document.getElementById("loginTab");
    const registerTab = document.getElementById("registerTab");

    if (tabName === "login") {
        loginTab.style.display = "block";
        registerTab.style.display = "none";
    } else {
        loginTab.style.display = "none";
        registerTab.style.display = "block";
    }
}

// Smooth scroll to Features section
function scrollToFeatures() {
    const section = document.getElementById("features");
    if (section) section.scrollIntoView({ behavior: "smooth" });
}

// Close modal if clicking outside modal content
window.onclick = function(event) {
    const modal = document.getElementById("authModal");
    if (event.target === modal) {
        closeAuthModal();
    }
};
