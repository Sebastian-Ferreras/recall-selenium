const TOKEN_KEY = "recall-token";
const USER_KEY = "recall-user";
const LOGIN_URL = "/login.html";

function read(key) {
  try {
    return sessionStorage.getItem(key);
  } catch {
    return null;
  }
}

export function getToken() {
  return read(TOKEN_KEY);
}

export function getUserName() {
  return read(USER_KEY);
}

export function saveSession(response) {
  try {
    sessionStorage.setItem(TOKEN_KEY, response.token);
    sessionStorage.setItem(USER_KEY, response.userName);
  } catch {
    // sin almacenamiento la sesion no se puede mantener, la pagina siguiente pedira el login
  }
}

export function clearSession() {
  try {
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(USER_KEY);
  } catch {
    // nada que limpiar si el almacenamiento no esta disponible
  }
}

export function requireSession() {
  if (!getToken()) {
    location.replace(LOGIN_URL);
    return false;
  }
  return true;
}

export function redirectIfLoggedIn() {
  if (getToken()) {
    location.replace("/");
    return true;
  }
  return false;
}

export function logout() {
  clearSession();
  location.replace(LOGIN_URL);
}

export function initSessionHeader() {
  const userName = getUserName() ?? "";
  const button = document.getElementById("user-menu");
  const panel = document.getElementById("user-panel");

  document.getElementById("current-user").textContent = userName;
  document.getElementById("user-initial").textContent = userName.charAt(0).toUpperCase();
  document.getElementById("logout").addEventListener("click", logout);

  function setOpen(open) {
    panel.hidden = !open;
    button.setAttribute("aria-expanded", String(open));
  }

  button.addEventListener("click", () => setOpen(panel.hidden));
  document.addEventListener("click", (event) => {
    if (!panel.hidden && !button.contains(event.target) && !panel.contains(event.target)) {
      setOpen(false);
    }
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !panel.hidden) {
      setOpen(false);
      button.focus();
    }
  });
}
