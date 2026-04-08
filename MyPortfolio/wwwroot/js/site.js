// Mobil Menü Aç/Kapa Fonksiyonu
        function toggleMenu() {
            const navList = document.getElementById('nav-list');
            if (window.innerWidth <= 768) {
                navList.classList.toggle('active');
            }
        }

        // TEMA DEĞİŞTİRME (DARK/LIGHT MODE) İŞLEMLERİ
        const themeToggleBtn = document.getElementById('theme-toggle');
        const themeIcon = themeToggleBtn.querySelector('i');
        const body = document.body;

        // Daha önce seçilen temayı hatırla (LocalStorage)
        const currentTheme = localStorage.getItem('theme');
        if (currentTheme === 'light') {
            body.classList.add('light-mode');
            themeIcon.classList.remove('fa-moon');
            themeIcon.classList.add('fa-sun');
        }

        // Butona tıklanınca temayı değiştir
        themeToggleBtn.addEventListener('click', () => {
            body.classList.toggle('light-mode');
            if (body.classList.contains('light-mode')) {
                themeIcon.classList.remove('fa-moon');
                themeIcon.classList.add('fa-sun');
                localStorage.setItem('theme', 'light');
            } else {
                themeIcon.classList.remove('fa-sun');
                themeIcon.classList.add('fa-moon');
                localStorage.setItem('theme', 'dark');
            }
        });

        // YUMUŞAK KAYDIRMA (SMOOTH SCROLL)
        document.querySelectorAll('a[href^="#"]').forEach(anchor => {
            anchor.addEventListener('click', function (e) {
                e.preventDefault();
                const targetId = this.getAttribute('href');
                if (targetId === '#') return;
                const targetElement = document.querySelector(targetId);
                if (!targetElement) return;
                const navbarOffset = 90; // Navbar yüksekliği kadar pay bırak
                const targetPosition = targetElement.getBoundingClientRect().top + window.pageYOffset - navbarOffset;
                const startPosition = window.pageYOffset;
                const distance = targetPosition - startPosition;
                const duration = 800; // Geçiş süresi (ms)
                let start = null;
                
                // Animasyon fonksiyonu
                function animation(currentTime) {
                    if (start === null) start = currentTime;
                    const timeElapsed = currentTime - start;
                    const ease = function(t) { return t < 0.5 ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1; };
                    const progress = Math.min(timeElapsed / duration, 1);
                    window.scrollTo(0, startPosition + (distance * ease(progress)));
                    if (timeElapsed < duration) { requestAnimationFrame(animation); }
                }
                requestAnimationFrame(animation);
            });
        });

        // PROJE FİLTRELEME İŞLEMLERİ
        const filterBtns = document.querySelectorAll('.categories button');
        const projectCards = document.querySelectorAll('.project-card');
        filterBtns.forEach(btn => {
            btn.addEventListener('click', () => {
                // Aktif butonu güncelle
                filterBtns.forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                
                // Kartları filtrele
                const filterValue = btn.getAttribute('data-filter');
                projectCards.forEach(card => {
                    card.classList.remove('show');
                    if(filterValue === 'all' || card.getAttribute('data-category') === filterValue) {
                        card.classList.remove('hide'); card.classList.add('show');
                    } else { card.classList.add('hide'); }
                });
            });
        });

        // SCROLL SIRASINDA NAVBAR VE AKTİF LİNK GÜNCELLEME
        window.addEventListener('scroll', () => {
            let current = '';
            // Hangi bölümde olduğumuzu tespit et
            document.querySelectorAll('section').forEach(section => {
                const sectionTop = section.offsetTop;
                if(scrollY >= (sectionTop - 300)) { current = section.getAttribute('id'); }
            });
            // Navbar linkini aktif yap
            document.querySelectorAll('nav ul li a').forEach(li => {
                li.classList.remove('active-link');
                if(li.getAttribute('href').includes(current)) { li.classList.add('active-link'); }
            });
            // Navbar arka planını koyulaştır
            const navbar = document.querySelector('nav');
            if (window.scrollY > 50) { navbar.classList.add('scrolled'); } else { navbar.classList.remove('scrolled'); }
        });