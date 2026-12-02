import { ApiError, login } from "/js/api.js";
import { redirectIfLoggedIn, saveSession } from "/js/auth.js";
import { firstMessage, setFieldError } from "/js/ui.js";

export function initLoginPage() {
  if (redirectIfLoggedIn()) {
    return;
  }

  const form = {
    element: document.getElementById("auth-form"),
    username: document.getElementById("username"),
    usernameError: document.getElementById("username-error"),
    password: document.getElementById("password"),
    passwordError: document.getElementById("password-error"),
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
  ]) {
    input.addEventListener("input", () => {
      setFieldError(input, error, null);
      form.formError.hidden = true;
    });
  }
  form.username.focus();
}

function clearErrors(form) {
  setFieldError(form.username, form.usernameError, null);
  setFieldError(form.password, form.passwordError, null);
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
  form.submit.textContent = "Entrando...";
  try {
    const session = await login({ userName, password: form.password.value });
    saveSession(session);
    location.replace("/");
  } catch (error) {
    showError(form, error);
    form.submit.disabled = false;
    form.submit.textContent = "Iniciar sesion";
  }
}

function showError(form, error) {
  if (!(error instanceof ApiError)) {
    throw error;
  }

  const userMessage = firstMessage(error.errors.UserName);
  const passwordMessage = firstMessage(error.errors.Password);
  setFieldError(form.username, form.usernameError, userMessage);
  setFieldError(form.password, form.passwordError, passwordMessage);

  if (userMessage) {
    form.username.focus();
    return;
  }
  if (passwordMessage) {
    form.password.focus();
    return;
  }

  form.formError.querySelector("span").textContent = error.message;
  form.formError.hidden = false;
  if (error.status === 401) {
    form.password.select();
  }
}
