function toggleProfileMenu() {
            const menu = document.getElementById('profile-dropdown');
            
            // Toggle işlemi: Açıksa kapat, kapalıysa aç
            if (menu.classList.contains('dropdown-hidden')) {
                menu.classList.remove('dropdown-hidden');
                menu.classList.add('dropdown-visible');
            } else {
                menu.classList.remove('dropdown-visible');
                menu.classList.add('dropdown-hidden');
            }
        }

        // Menü dışına tıklanınca kapatma
        window.onclick = function(event) {
            const menu = document.getElementById('profile-dropdown');
            const btn = document.getElementById('profile-btn');

            // Eğer tıklanan yer buton veya menü DEĞİLSE kapat
            if (!btn.contains(event.target) && !menu.contains(event.target)) {
                if (menu.classList.contains('dropdown-visible')) {
                    menu.classList.remove('dropdown-visible');
                    menu.classList.add('dropdown-hidden');
                }
            }
        }

document.addEventListener('DOMContentLoaded', function(){
  const toggleButtons = document.querySelectorAll('[data-confirm]');
  toggleButtons.forEach(btn=>{
    btn.addEventListener('click', function(e){
      const message = btn.getAttribute('data-confirm');
      if(message && !window.confirm(message)){ e.preventDefault(); }
    });
  });
});
