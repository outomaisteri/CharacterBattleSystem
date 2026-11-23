using UnityEngine;

namespace Cthulhu.Systems
{
	public class PersistentSingleton<T> : MonoBehaviour where T : Component
	{
		[Tooltip("if this is true, this singleton will auto detach if it finds itself parented on awake")]
		public bool UnparentOnAwake = true;

		public static bool HasInstance => instance != null;
		public static T Current => instance;

		protected static T instance;

		public static T Instance
		{
			get
			{
				if (instance == null)
				{
					instance = FindFirstObjectByType<T>();
					if (instance == null)
					{
						var obj = new GameObject();
						obj.name = typeof(T).Name + "AutoCreated";
						instance = obj.AddComponent<T>();
					}
				}

				return instance;
			}
		}

		protected virtual void Awake()
			=> this.InitializeSingleton();

		protected virtual void InitializeSingleton()
		{
			if (!Application.isPlaying)
				return;

			if (instance != null)
			{
				if (instance != this)
					Destroy(this.gameObject);
				return;
			}

			if (this.UnparentOnAwake)
				this.transform.SetParent(null);

			instance = this as T;
			DontDestroyOnLoad(this.gameObject);
			this.enabled = true;
		}
	}
}