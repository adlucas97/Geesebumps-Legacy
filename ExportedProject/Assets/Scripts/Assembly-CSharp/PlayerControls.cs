using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PlayerControls : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct PlayerControlActions
	{
		private PlayerControls m_Wrapper;

		public InputAction Jump => m_Wrapper.m_PlayerControl_Jump;

		public bool enabled => Get().enabled;

		public PlayerControlActions(PlayerControls wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_PlayerControl;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(PlayerControlActions set)
		{
			return set.Get();
		}

		public void SetCallbacks(IPlayerControlActions instance)
		{
			if (m_Wrapper.m_PlayerControlActionsCallbackInterface != null)
			{
				Jump.started -= m_Wrapper.m_PlayerControlActionsCallbackInterface.OnJump;
				Jump.performed -= m_Wrapper.m_PlayerControlActionsCallbackInterface.OnJump;
				Jump.canceled -= m_Wrapper.m_PlayerControlActionsCallbackInterface.OnJump;
			}
			m_Wrapper.m_PlayerControlActionsCallbackInterface = instance;
			if (instance != null)
			{
				Jump.started += instance.OnJump;
				Jump.performed += instance.OnJump;
				Jump.canceled += instance.OnJump;
			}
		}
	}

	public interface IPlayerControlActions
	{
		void OnJump(InputAction.CallbackContext context);
	}

	private readonly InputActionMap m_PlayerControl;

	private IPlayerControlActions m_PlayerControlActionsCallbackInterface;

	private readonly InputAction m_PlayerControl_Jump;

	private int m_MobileSchemeIndex = -1;

	private int m_KeyboardSchemeIndex = -1;

	private int m_UISchemeIndex = -1;

	public InputActionAsset asset { get; }

	public InputBinding? bindingMask
	{
		get
		{
			return asset.bindingMask;
		}
		set
		{
			asset.bindingMask = value;
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return asset.devices;
		}
		set
		{
			asset.devices = value;
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public IEnumerable<InputBinding> bindings => asset.bindings;

	public PlayerControlActions PlayerControl => new PlayerControlActions(this);

	public InputControlScheme MobileScheme
	{
		get
		{
			if (m_MobileSchemeIndex == -1)
			{
				m_MobileSchemeIndex = asset.FindControlSchemeIndex("Mobile");
			}
			return asset.controlSchemes[m_MobileSchemeIndex];
		}
	}

	public InputControlScheme KeyboardScheme
	{
		get
		{
			if (m_KeyboardSchemeIndex == -1)
			{
				m_KeyboardSchemeIndex = asset.FindControlSchemeIndex("Keyboard");
			}
			return asset.controlSchemes[m_KeyboardSchemeIndex];
		}
	}

	public InputControlScheme UIScheme
	{
		get
		{
			if (m_UISchemeIndex == -1)
			{
				m_UISchemeIndex = asset.FindControlSchemeIndex("UI");
			}
			return asset.controlSchemes[m_UISchemeIndex];
		}
	}

	public PlayerControls()
	{
		asset = InputActionAsset.FromJson("{\n    \"name\": \"PlayerControls\",\n    \"maps\": [\n        {\n            \"name\": \"Player Control\",\n            \"id\": \"ef0603a9-a9cc-4834-a690-1b90767bb6c7\",\n            \"actions\": [\n                {\n                    \"name\": \"Jump\",\n                    \"type\": \"Button\",\n                    \"id\": \"a0138833-cadc-4c81-afdf-b206d6292224\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"Press(pressPoint=0.5)\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"420b2895-e63e-4e4a-b9bb-796a4735ad11\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard;UI\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": [\n        {\n            \"name\": \"Mobile\",\n            \"bindingGroup\": \"Mobile\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Touchscreen>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Keyboard\",\n            \"bindingGroup\": \"Keyboard\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Keyboard>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"UI\",\n            \"bindingGroup\": \"UI\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<AndroidGamepad>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        }\n    ]\n}");
		m_PlayerControl = asset.FindActionMap("Player Control", throwIfNotFound: true);
		m_PlayerControl_Jump = m_PlayerControl.FindAction("Jump", throwIfNotFound: true);
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset);
	}

	public bool Contains(InputAction action)
	{
		return asset.Contains(action);
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Enable()
	{
		asset.Enable();
	}

	public void Disable()
	{
		asset.Disable();
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return asset.FindBinding(bindingMask, out action);
	}
}
