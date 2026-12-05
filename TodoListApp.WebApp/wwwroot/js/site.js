// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Submit a form as soon as one of its drop-down lists marked with data-autosubmit changes,
// so the user does not need to press a separate button. Without JavaScript the button stays visible.
document.documentElement.classList.add('js');
document.addEventListener('change', function (event) {
    if (event.target.matches('select[data-autosubmit]') && event.target.form) {
        event.target.form.requestSubmit();
    }
});
