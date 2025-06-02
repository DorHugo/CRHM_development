import '@popperjs/core';
import 'bootstrap';
import 'bootstrap-icons/font/bootstrap-icons.css';
import 'bootstrap/dist/css/bootstrap.css';

// Custom CSS imports
import '../scss/site.scss';
import '../scss/HomePagina.scss';
import '../scss/Phase.scss';
import '../scss/Questionnaire.scss';
import '../scss/NavBar.scss';

console.log('The \'site\' bundle has been loaded!');

loadNavbar()

async function loadNavbar() {
    const navbarPlaceHolder = document.getElementById('navbar-placeholder') as HTMLDivElement;
    if (navbarPlaceHolder) {
        const response = await fetch(`/api/Organizations/GetNavbar`)
        let html = await response.text();
        navbarPlaceHolder.innerHTML = html;
    }
}


