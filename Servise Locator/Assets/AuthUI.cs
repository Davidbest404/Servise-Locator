using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Auth;

public class AuthUI : MonoBehaviour
{
    [Header("UI Elements")]
    public InputField emailInputField;
    public InputField passwordInputField;
    public Button registerButton;
    public Button loginButton;
    public Text messageText;

    private FirebaseAuth auth;
    private bool isFirebaseReady = false;
    private Queue<Action> mainThreadActions = new Queue<Action>();

    void Start()
    {
        // Проверяем, что UI элементы назначены
        if (emailInputField == null) Debug.LogError("emailInputField not assigned!");
        if (passwordInputField == null) Debug.LogError("passwordInputField not assigned!");
        if (registerButton == null) Debug.LogError("registerButton not assigned!");
        if (loginButton == null) Debug.LogError("loginButton not assigned!");
        if (messageText == null) Debug.LogError("messageText not assigned!");

        // Блокируем кнопки до инициализации Firebase
        registerButton.interactable = false;
        loginButton.interactable = false;
        messageText.text = "Initializing Firebase...";

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
            if (task.Result == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                isFirebaseReady = true;
                Debug.Log("Firebase Auth ready");
                RunOnMainThread(() => {
                    messageText.text = "";
                    registerButton.interactable = true;
                    loginButton.interactable = true;
                });
            }
            else
            {
                Debug.LogError($"Firebase dependencies error: {task.Result}");
                RunOnMainThread(() => messageText.text = "Firebase init failed");
            }
        });

        registerButton.onClick.AddListener(RegisterUser);
        loginButton.onClick.AddListener(LoginUser);
    }

    void Update()
    {
        lock (mainThreadActions)
        {
            while (mainThreadActions.Count > 0)
            {
                mainThreadActions.Dequeue()?.Invoke();
            }
        }
    }

    private void RunOnMainThread(Action action)
    {
        lock (mainThreadActions)
        {
            mainThreadActions.Enqueue(action);
        }
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return false;
        try
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
        catch { return false; }
    }

    private void RegisterUser()
    {
        // Дополнительная проверка на null
        if (!isFirebaseReady || auth == null)
        {
            messageText.text = "Firebase not ready. Please wait.";
            return;
        }
        if (emailInputField == null || passwordInputField == null || messageText == null)
        {
            Debug.LogError("UI references are null in RegisterUser");
            return;
        }

        string email = emailInputField.text.Trim();
        string password = passwordInputField.text;

        if (!IsValidEmail(email))
        {
            messageText.text = "Invalid email format.";
            return;
        }
        if (string.IsNullOrEmpty(password) || password.Length < 6)
        {
            messageText.text = "Password must be at least 6 characters.";
            return;
        }

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWith(task => {
            if (task.IsFaulted || task.IsCanceled)
            {
                string error = task.Exception?.InnerException?.Message ?? "Registration failed";
                Debug.LogError(error);
                RunOnMainThread(() => messageText.text = error);
                return;
            }
            RunOnMainThread(() => {
                messageText.text = "Welcome!";
                Debug.Log("User registered: " + task.Result.User.Email);
                // Очистка полей (опционально)
                emailInputField.text = "";
                passwordInputField.text = "";
            });
        });
    }

    private void LoginUser()
    {
        if (!isFirebaseReady || auth == null)
        {
            messageText.text = "Firebase not ready. Please wait.";
            return;
        }
        if (emailInputField == null || passwordInputField == null || messageText == null)
        {
            Debug.LogError("UI references are null in LoginUser");
            return;
        }

        string email = emailInputField.text.Trim();
        string password = passwordInputField.text;

        if (!IsValidEmail(email))
        {
            messageText.text = "Invalid email format.";
            return;
        }
        if (string.IsNullOrEmpty(password))
        {
            messageText.text = "Password cannot be empty.";
            return;
        }

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWith(task => {
            if (task.IsFaulted || task.IsCanceled)
            {
                string error = task.Exception?.InnerException?.Message ?? "Login failed";
                Debug.LogError(error);
                RunOnMainThread(() => messageText.text = error);
                return;
            }
            RunOnMainThread(() => {
                messageText.text = "Welcome!";
                Debug.Log("User logged in: " + task.Result.User.Email);
                emailInputField.text = "";
                passwordInputField.text = "";
            });
        });
    }
}