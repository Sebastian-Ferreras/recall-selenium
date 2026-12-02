import { ApiError, register } from "/js/api.js";
import { redirectIfLoggedIn, saveSession } from "/js/auth.js";
import { firstMessage, setFieldError } from "/js/ui.js";

const USERNAME_TAKEN = "El usuario no esta disponible";

export function initRegisterPage() {
  if (redirectIfLoggedIn()) {
    return;
  }

  const form = {
    element: document.getElementById("auth-form"),
    username: document.getElementById("username"),
    usernameError: document.getElementById("username-error"),
    password: document.getElementById("password"),
    passwordError: document.getElementById("password-error"),
    confirm: document.getElementById("password-confirm"),
    confirmError: document.getElementById("password-confirm-error"),
    formError: document.getElementById("form-error"),
    submit: document.getElementById("auth-submit"),
  };

  form.element.addEventListener("submit", (event) => {
    event.preventDefault();
    submitForm(form);
  });
  for (const [input, error] of [
    [form.username, form.usernameError],
    [form.password, form.passwordError],
    [form.confirm, form.confirmError],
  ]) {
    input.addEventListener("input", () => setFieldError(input, error, null));
  }
  form.username.focus();
}

function clearErrors(form) {
  setFieldError(form.username, form.usernameError, null);
  setFieldError(form.password, form.passwordError, null);
  setFieldError(form.confirm, form.confirmError, null);
  form.formError.hidden = true;
}

function validate(form, userName) {
  const errors = [];
  if (!userName) {
    errors.push([form.username, form.usernameError, "El usuario es obligatorio"]);
  }
  if (!form.password.value) {
    errors.push([form.password, form.passwordError, "La contraseña es obligatoria"]);
  }
  if (!form.confirm.value) {
    errors.push([form.confirm, form.confirmError, "Confirma la contraseña"]);
  } else if (form.password.value && form.confirm.value !== form.password.value) {
    errors.push([form.confirm, form.confirmError, "Las contraseñas no coinciden"]);
  }
  return errors;
}

async function submitForm(form) {
  clearErrors(form);

  const userName = form.username.value.trim();
  const errors = validate(form, userName);
  for (const [input, error, message] of errors) {
    setFieldError(input, error, message);
  }
  if (errors.length > 0) {
    errors[0][0].focus();
    return;
  }

  form.submit.disabled = true;
  form.submit.textContent = "Creando cuenta...";
  try {
    const session = await register({ userName, password: form.password.value });
    saveSession(session);
    location.replace("/");
  } catch (error) {
    showError(form, error);
    form.submit.disabled = false;
    form.submit.textContent = "Crear cuenta";
  }
}

function showError(form, error) {
  if (!(error instanceof ApiError)) {
    throw error;
  }

  if (error.status === 409) {
    setFieldError(form.username, form.usernameError, USERNAME_TAKEN);
    form.username.focus();
    return;
  }

  const userMessage = firstMessage(error.errors.UserName);
  const passwordMessage = firstMessage(error.errors.Password);
  setFieldError(form.username, form.usernameError, userMessage);
  setFieldError(form.password, form.passwordError, passwordMessage);

  if (userMessage) {
    form.username.focus();
  } else if (passwordMessage) {
    form.password.focus();
  } else {
    form.formError.querySelector("span").textContent = error.message;
    form.formError.hidden = false;
  }
}
