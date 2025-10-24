// Add (or extend) this file which runs on your landing page; it intercepts the register form submission in the modal.
// It requires the register partial's form to have id="registerForm".
// This uses fetch and expects JSON { success: true } on success or { success:false, html: "<partial html>" } on validation failure.

document.addEventListener('DOMContentLoaded', function () {
    // delegate because the register partial is loaded into the modal dynamically
    document.body.addEventListener('submit', function (e) {
        var form = e.target;
        if (!form || form.id !== 'registerForm') return;
        e.preventDefault();

        var url = form.action || window.location.href;
        var formData = new FormData(form);

        // optionally show UI busy indicator
        var submitButton = form.querySelector('button[type="submit"]');
        if (submitButton) {
            submitButton.disabled = true;
            submitButton.dataset.origText = submitButton.textContent;
            submitButton.textContent = 'Registering...';
        }

        fetch(url, {
            method: 'POST',
            body: formData,
            credentials: 'same-origin',
            headers: {
                'X-Requested-With': 'XMLHttpRequest' // server can detect AJAX calls by this header
            }
        }).then(function (res) {
            // We expect JSON in the AJAX path above
            return res.json().catch(function () {
                // Not JSON — fallback to full navigation (let browser handle)
                window.location.href = url;
            });
        }).then(function (data) {
            if (!data) return;
            if (data.success) {
                // Close modal and show success
                var modal = document.getElementById('authModal');
                if (modal) modal.style.display = 'none';
                // optionally show a toast / message
                alert(data.message || 'Registration successful. Please log in.');
            } else if (data.html) {
                // Replace modal content with server-rendered partial (contains validation messages)
                var registerPane = document.getElementById('registerPane');
                if (registerPane) registerPane.innerHTML = data.html;
            } else if (data.errors) {
                // Or server returned structured errors
                // show them on the form (simple example)
                var errContainer = document.getElementById('authError');
                if (errContainer) errContainer.textContent = data.errors.join(', ');
            }
        }).catch(function (err) {
            console.error('Register failed', err);
            alert('Registration failed. Try again later.');
        }).finally(function () {
            if (submitButton) {
                submitButton.disabled = false;
                submitButton.textContent = submitButton.dataset.origText || 'Register';
            }
        });

        return false;
    }, true);
});