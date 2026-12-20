// Shared header auth state: shows "Войти" when logged out,
// and email/nickname + gray "Выйти" button when logged in.
(function () {
  'use strict';

  var cfg = window.RUSTLAB_SUPABASE;
  if (!cfg || !cfg.url || !cfg.key) return;

  var client = null;
  var logoutHandler = null;
  var LOGOUT_ICON = '<svg class="icon" viewBox="0 0 24 24" aria-hidden="true"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4M16 17l5-5-5-5M21 12H9"/></svg>';

  function findLogin() {
    return document.querySelector('.header-login, .tool-login');
  }

  function displayName(user) {
    var meta = (user && user.user_metadata) || {};
    return meta.username || meta.full_name || meta.name || (user && user.email) || 'Аккаунт';
  }

  function render(user) {
    var login = findLogin();
    if (!login) return;
    var parent = login.parentElement;
    var isTool = login.classList.contains('tool-login');
    var chip = parent.querySelector(isTool ? '.tool-user' : '.header-user');
    var logout = parent.querySelector(isTool ? '.tool-logout' : '.header-logout');

    if (!user) {
      if (chip) chip.remove();
      if (logout) logout.remove();
      login.hidden = false;
      return;
    }

    if (!chip) {
      chip = document.createElement('span');
      chip.className = isTool ? 'tool-user' : 'header-user';
      parent.insertBefore(chip, login);
    }
    chip.textContent = displayName(user);
    chip.title = user.email || displayName(user);

    if (!logout) {
      logout = document.createElement('button');
      logout.type = 'button';
      logout.className = isTool ? 'tool-logout tool-button' : 'header-logout';
      var label = isTool && document.documentElement.lang === 'en' ? 'Sign out' : 'Выйти';
      logout.innerHTML = LOGOUT_ICON + '<span' + (isTool ? ' data-tool-text="logout"' : '') + '>' + label + '</span>';
      logout.addEventListener('click', function () {
        if (logoutHandler) logoutHandler();
      });
      parent.insertBefore(logout, login);
    }
    login.hidden = true;
  }

  function start() {
    if (!findLogin()) return;

    // On account.html auth.js is loaded and owns the client.
    if (typeof rustlabAuth !== 'undefined') {
      logoutHandler = function () { rustlabAuth.signOut(); };
      rustlabAuth.onAuthStateChange(function (user) { render(user); });
      render(rustlabAuth.getCurrentUser());
      return;
    }

    if (!window.supabase) return;
    client = window.supabase.createClient(cfg.url, cfg.key);
    logoutHandler = function () { client.auth.signOut(); };
    client.auth.getSession().then(function (res) {
      var session = res && res.data && res.data.session;
      render(session ? session.user : null);
    }).catch(function () {});
    client.auth.onAuthStateChange(function (_event, session) {
      render(session ? session.user : null);
    });
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', start);
  } else {
    start();
  }
})();
