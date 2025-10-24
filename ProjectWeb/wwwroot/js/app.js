/* Updated app.js — only the initProfileMenu part was hardened; the rest of the AppManager is kept as before.
   Replace your existing wwwroot/js/app.js with this file so the profile dropdown is initialized reliably.
   Note: I kept console.debug calls to aid verification; you can remove them after testing. */
class AppManager {
    constructor() {
        this.currentSection = 'overview';
        this.ttsEnabled = false;
        this.synth = null;
        this._profileMenu = null;
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.initializeTTS();
        this.setupScrollAnimations();
        this.initProfileMenu();          // initialize profile dropdown behavior
        this.checkOnboardingStatus();
    }

    setupEventListeners() {
        // Modal close on outside click
        document.addEventListener('click', (e) => {
            if (e.target.classList && e.target.classList.contains('modal')) {
                this.closeAllModals();
            }
        });

        // Keyboard shortcuts - global Escape closes modals and profile menu
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                this.closeAllModals();
                this.closeProfileMenu();
            }
        });

        // Handle window resize for responsive charts
        window.addEventListener('resize', this.debounce(() => {
            if (window.insightsManager) {
                window.insightsManager.updateCharts();
            }
        }, 250));

        // Navbar scroll effect (if you have #navbar)
        window.addEventListener('scroll', this.debounce(() => {
            this.handleNavbarScroll();
        }, 10));
    }

    handleNavbarScroll() {
        const navbar = document.getElementById('navbar');
        if (navbar) {
            if (window.scrollY > 50) {
                navbar.classList.add('scrolled');
            } else {
                navbar.classList.remove('scrolled');
            }
        }
    }

    setupScrollAnimations() {
        const observerOptions = {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        };

        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'translateY(0)';
                }
            });
        }, observerOptions);

        document.querySelectorAll('.feature-card, .stat-card, .chart-container').forEach(el => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(20px)';
            el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
            observer.observe(el);
        });
    }

    initializeTTS() {
        if ('speechSynthesis' in window) {
            this.synth = window.speechSynthesis;
            this.loadVoices();
            if (speechSynthesis.onvoiceschanged !== undefined) {
                speechSynthesis.onvoiceschanged = () => this.loadVoices();
            }
        } else {
            console.warn('Text-to-Speech is not supported in this browser');
            const voiceControls = document.querySelector('.voice-controls');
            if (voiceControls) voiceControls.style.display = 'none';
        }
    }

    loadVoices() {
        if (this.synth) {
            this.voices = this.synth.getVoices();
            this.selectedVoice = this.voices.find(voice =>
                (voice.lang && voice.lang.startsWith('en') && (voice.name.includes('Google') || voice.name.includes('Microsoft') || voice.name.includes('Natural')))
            ) || this.voices.find(voice => voice.lang && voice.lang.startsWith('en'));
        }
    }

    // Navigation functions (omitted unchanged methods for brevity in this file block)
    /* ... other methods from your existing AppManager should remain here ... */

    // Profile dropdown initialization (hardened)
    initProfileMenu() {
        const toggle = document.getElementById('profileToggle');
        const menu = document.getElementById('profileMenu');

        if (!toggle || !menu) {
            console.debug('Profile toggle or menu not found (initProfileMenu). toggle:', !!toggle, 'menu:', !!menu);
            return;
        }

        // Hide menu explicitly on init (inline style + class)
        menu.classList.remove('show');
        menu.style.display = 'none';
        menu.style.opacity = '0';
        menu.style.pointerEvents = 'none';
        toggle.setAttribute('aria-expanded', 'false');

        const openMenu = () => {
            menu.classList.add('show');
            menu.style.display = 'block';
            // Force layout so transitions can apply
            // eslint-disable-next-line no-unused-expressions
            menu.offsetHeight;
            menu.style.opacity = '1';
            menu.style.transform = 'translateY(0) scale(1)';
            menu.style.pointerEvents = 'auto';
            toggle.setAttribute('aria-expanded', 'true');

            // Move focus to first focusable item
            const focusable = menu.querySelector('a, button, [tabindex]:not([tabindex="-1"])');
            if (focusable) focusable.focus();
            console.debug('Profile menu opened');
        };

        const closeMenu = () => {
            menu.classList.remove('show');
            menu.style.opacity = '0';
            menu.style.transform = 'translateY(-6px) scale(.98)';
            menu.style.pointerEvents = 'none';
            // hide after transition for accessibility / screen readers
            setTimeout(() => {
                if (!menu.classList.contains('show')) {
                    menu.style.display = 'none';
                }
            }, 180);
            toggle.setAttribute('aria-expanded', 'false');
            console.debug('Profile menu closed');
        };

        // store references
        this._profileMenu = { toggle, menu, openMenu, closeMenu };

        // toggle on click
        toggle.addEventListener('click', (e) => {
            e.stopPropagation();
            if (menu.classList.contains('show')) closeMenu(); else openMenu();
        });

        // keyboard support on toggle
        toggle.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                toggle.click();
            } else if (e.key === 'Escape') {
                closeMenu();
            }
        });

        // prevent menu clicks from bubbling to document (which would close it)
        menu.addEventListener('click', (e) => {
            e.stopPropagation();
        });

        // close when clicking outside
        document.addEventListener('click', (e) => {
            if (!menu.contains(e.target) && !toggle.contains(e.target)) {
                closeMenu();
            }
        });

        // close on Escape when focus inside menu
        menu.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                closeMenu();
                toggle.focus();
            }
        });

        console.debug('initProfileMenu initialized');
    }

    // allow outside callers (global) to close the profile menu
    closeProfileMenu() {
        if (this._profileMenu && typeof this._profileMenu.closeMenu === 'function') {
            this._profileMenu.closeMenu();
        }
    }

    // rest of AppManager methods...
}

// Initialize AppManager
let appManager;

document.addEventListener('DOMContentLoaded', () => {
    appManager = new AppManager();

    // Make functions globally available
    window.showSection = (section) => appManager.showSection(section);
    window.toggleTTS = () => appManager.toggleTTS();
    window.editProfile = () => appManager.editProfile();
    window.exportData = () => appManager.exportData();
    window.closeProfileMenu = () => appManager.closeProfileMenu();
});

// Export for bundlers/tests
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { AppManager };
}

// attach global ref
window.AppManager = AppManager;