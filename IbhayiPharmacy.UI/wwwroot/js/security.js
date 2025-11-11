// security.js - Back Button Prevention and Security System
// Fully updated for apps hosted in a subfolder (e.g., /grp-04-10)

class BackButtonBlocker {
    constructor(options = {}) {
        this.initialized = false;
        this.logoutFlag = 'userLoggedOut';
        this.sessionFlag = 'userSessionActive';
        this.options = {
            enabled: true,
            debug: false,
            ...options
        };

        // Dynamic URLs
        this.urls = {
            base: window.location.origin,
            home: null,
            login: null,
            current: window.location.href,
            appBase: this.detectAppBase()
        };
    }

    // Detect subfolder path dynamically
    detectAppBase() {
        const pathParts = window.location.pathname.split('/');
        if (pathParts.length > 1 && pathParts[1].length > 0 && pathParts[1] !== 'Home') {
            return '/' + pathParts[1]; // e.g., /grp-04-10
        }
        return '';
    }

    init() {
        if (this.initialized || !this.options.enabled) return;

        this.urls.home = this.urls.appBase + '/Home/Index';
        this.urls.login = this.urls.appBase + '/Home/Login';

        this.log('Initializing Back Button Blocker...', this.urls);

        this.checkLogoutStatus();
        this.setupHistoryManipulation();
        this.setSessionFlag();
        this.setupLogoutListener();
        this.initialized = true;
    }

    checkLogoutStatus() {
        if (sessionStorage.getItem(this.logoutFlag) === 'true') {
            this.log('Logout flag detected, redirecting to login...');
            this.clearSession();
            this.redirectToLogin();
            return false;
        }
        return true;
    }

    setSessionFlag() {
        sessionStorage.setItem(this.sessionFlag, 'true');
        this.log('Session flag set');
    }

    setupHistoryManipulation() {
        window.onpopstate = null;
        if (history.pushState) history.pushState({ backButtonBlocked: true }, null, location.href);

        window.addEventListener('popstate', () => {
            this.log('Back button detected...');
            if (this.shouldBlockNavigation()) {
                if (history.pushState) history.pushState({ backButtonBlocked: true }, null, location.href);
                this.showNavigationBlockedMessage();
                if (this.isTryingToAccessLoggedOutPage()) this.redirectToLogin();
            }
        });
    }

    setupLogoutListener() {
        const confirmLogoutBtn = document.getElementById('confirmLogoutBtn');
        if (confirmLogoutBtn) {
            confirmLogoutBtn.addEventListener('click', () => this.setLogoutFlag());
        }
        document.querySelectorAll('form[action*="Logout"], form[action*="logout"]').forEach(form => {
            form.addEventListener('submit', () => this.setLogoutFlag());
        });
    }

    shouldBlockNavigation() {
        return sessionStorage.getItem(this.sessionFlag) === 'true';
    }

    isTryingToAccessLoggedOutPage() {
        return sessionStorage.getItem(this.logoutFlag) === 'true' || !sessionStorage.getItem(this.sessionFlag);
    }

    showNavigationBlockedMessage() {
        const existing = document.getElementById('navigation-blocked-message');
        if (existing) existing.remove();

        const msg = document.createElement('div');
        msg.id = 'navigation-blocked-message';
        msg.className = 'alert alert-warning alert-dismissible fade show position-fixed top-0 start-50 translate-middle-x mt-3';
        msg.style.zIndex = '9999';
        msg.style.minWidth = '400px';
        msg.innerHTML = `
            <i class="fas fa-shield-alt me-2"></i>
            <strong>Security Notice:</strong> Back navigation is disabled.
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;
        document.body.appendChild(msg);

        setTimeout(() => { if (msg.parentNode) msg.remove(); }, 4000);
    }

    redirectToLogin() {
        const loginUrl = this.urls.login || '/Home/Login';
        this.log(`Redirecting to login: ${loginUrl}`);
        const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
        window.location.href = `${loginUrl}?returnUrl=${returnUrl}`;
    }

    getHomeUrl() { return this.urls.home || '/'; }
    getLoginUrl() { return this.urls.login || '/Home/Login'; }

    setLogoutFlag() {
        this.log('Setting logout flag...');
        sessionStorage.setItem(this.logoutFlag, 'true');
        sessionStorage.removeItem(this.sessionFlag);
    }

    clearSession() {
        sessionStorage.removeItem(this.logoutFlag);
        sessionStorage.removeItem(this.sessionFlag);
        this.log('Session cleared');
    }

    disable() {
        this.options.enabled = false;
        this.clearSession();
        this.log('BackButtonBlocker disabled');
    }

    enable() {
        this.options.enabled = true;
        this.log('BackButtonBlocker enabled');
    }

    log(msg, data = null) {
        if (this.options.debug) console.log('[BackButtonBlocker] ' + msg, data || '');
    }
}

// Security Utilities
const SecurityUtils = {
    async submitLogout(options = {}) {
        const { onSuccess = null, onError = null } = options;

        const logoutBtn = document.getElementById('confirmLogoutBtn');
        let originalText = '';
        if (logoutBtn) {
            originalText = logoutBtn.innerHTML;
            logoutBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-1"></i> Logging out...';
            logoutBtn.disabled = true;
        }

        try {
            // Set logout flag
            if (window.BackButtonBlocker) window.BackButtonBlocker.setLogoutFlag();
            else {
                sessionStorage.setItem('userLoggedOut', 'true');
                sessionStorage.removeItem('userSessionActive');
            }

            const homeUrl = window.BackButtonBlocker?.getHomeUrl() || '/';

            if (onSuccess) onSuccess();
            setTimeout(() => { window.location.href = homeUrl; }, 800);

        } catch (error) {
            console.error('Logout error:', error);
            if (onError) onError(error);
            this.simpleRedirectLogout();
        } finally {
            if (logoutBtn) setTimeout(() => { logoutBtn.innerHTML = originalText; logoutBtn.disabled = false; }, 1500);
        }
    },

    simpleRedirectLogout() {
        sessionStorage.setItem('userLoggedOut', 'true');
        sessionStorage.removeItem('userSessionActive');
        const homeUrl = window.BackButtonBlocker?.getHomeUrl() || '/';
        window.location.href = homeUrl;
    },

    clearBrowserCache() {
        if ('caches' in window) caches.keys().then(names => names.forEach(name => caches.delete(name)));
        const keep = ['userSessionActive', 'userLoggedOut'];
        Object.keys(sessionStorage).forEach(k => { if (!keep.includes(k)) sessionStorage.removeItem(k); });
    },

    hardReload() { window.location.reload(true); }
};

// Cache Control
const CacheControl = {
    init() {
        this.setCacheControlMetaTags();
        this.interceptFetchRequests();
    },

    setCacheControlMetaTags() {
        const metas = [
            { 'http-equiv': 'Cache-Control', content: 'no-cache, no-store, must-revalidate' },
            { 'http-equiv': 'Pragma', content: 'no-cache' },
            { 'http-equiv': 'Expires', content: '0' }
        ];
        metas.forEach(meta => {
            if (!document.querySelector(`meta[http-equiv="${meta['http-equiv']}"]`)) {
                const el = document.createElement('meta');
                el.httpEquiv = meta['http-equiv'];
                el.content = meta.content;
                document.head.appendChild(el);
            }
        });
    },

    interceptFetchRequests() {
        const originalFetch = window.fetch;
        window.fetch = function (...args) {
            if (args[1]) args[1].headers = { ...args[1].headers, 'Cache-Control': 'no-cache', 'Pragma': 'no-cache' };
            return originalFetch.apply(this, args);
        };
    }
};

// Initialize
document.addEventListener('DOMContentLoaded', function () {
    const blocker = new BackButtonBlocker({ debug: false, enabled: true });
    blocker.init();
    CacheControl.init();

    window.BackButtonBlocker = blocker;
    window.SecurityUtils = SecurityUtils;

    // Logout button
    const btn = document.getElementById('confirmLogoutBtn');
    if (btn && !btn.hasAttribute('data-security-bound')) {
        btn.setAttribute('data-security-bound', 'true');
        btn.addEventListener('click', e => { e.preventDefault(); SecurityUtils.submitLogout(); });
    }

    console.log('🔒 Security initialized');
    console.log('📍 Home URL:', blocker.getHomeUrl());
    console.log('📍 Login URL:', blocker.getLoginUrl());
});
