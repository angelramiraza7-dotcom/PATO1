
using System.Collections;
using UnityEngine;

namespace patos_estructuras
{
    // Evolución de Program.cs / Panesyllaves.cs: el pato se mueve con A/D (o flechas),
    // salta hasta 2 veces con Space o W, planea lento tras el doble salto si mantienes la tecla,
    // cambia de sprite al saltar, interactúa con E, abre el inventario con I y usa ítems con 1, 2, 3.
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Movimiento")]
        public float velocidad = 4f;
        public float fuerzaSalto = 7f;
        public LayerMask capaSuelo;
        public Transform puntoSuelo;
        public float radioSuelo = 0.15f;

        [Header("Doble salto y descenso lento")]
        public int maxSaltos = 2;
        [Tooltip("Velocidad máxima de caída (negativa, ej. -1.5f) al mantener Space/W después del 2do salto.")]
        public float velocidadCaidaLenta = -1.5f;

        [Header("Animación de salto")]
        [Tooltip("Sprite cuando salta / está en el aire (alas extendidas y sin pies).")]
        public Sprite spriteSalto;
        [Tooltip("Opcional: si usas Animator, activa el parámetro booleano 'Saltando' al estar en el aire.")]
        public bool usarParametroAnimatorSaltando = false;

        [Header("Interacción")]
        public float radioInteraccion = 0.9f;

        [Header("Ítems")]
        public GameObject prefabPan;                 // opcional: lo que se ve al lanzar el pan
        public float distanciaPan = 4f;
        public float radioRuidoPan = 7f;
        public float radioPluma = 1.4f;
        public float segundosCosquillas = 4f;
        public float segundosCamuflaje = 6f;
        [Range(0.1f, 1f)] public float multiplicadorVisionCamuflaje = 0.35f;

        public bool EstaEscondido { get; private set; }
        public bool Camuflado { get; private set; }
        public int Direccion { get; private set; } = 1;
        public float MultiplicadorVisibilidad => Camuflado ? multiplicadorVisionCamuflaje : 1f;

        Rigidbody2D rb;
        SpriteRenderer sr;
        Animator anim;
        Sprite spriteNormal;
        HideSpot escondite;
        float entradaH;
        bool solicitarSalto;
        bool teclaSaltoMantenida;
        int saltosUsados;
        bool hizoDobleSalto;
        bool estaSaltandoVisual;
        float tiempoUltimoSalto;

        void Awake()
        {
            Instance = this;
            rb = GetComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            sr = GetComponentInChildren<SpriteRenderer>();
            anim = GetComponentInChildren<Animator>();

            if (sr != null)
            {
                spriteNormal = sr.sprite;
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.Estado != EstadoJuego.Jugando)
            {
                entradaH = 0f;
                solicitarSalto = false;
                teclaSaltoMantenida = false;
                return;
            }

            if (Input.GetKeyDown(KeyCode.I)) GestorInventario.AlternarPanel();
            if (Input.GetKeyDown(KeyCode.Alpha1)) PulsarSlot(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) PulsarSlot(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) PulsarSlot(2);
            if (Input.GetKeyDown(KeyCode.E)) Interactuar();

            float h = 0f;
            if (!EstaEscondido)
            {
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;

                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
                {
                    solicitarSalto = true;
                }

                teclaSaltoMantenida = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W);
            }
            else
            {
                teclaSaltoMantenida = false;
            }

            entradaH = h;

            if (h != 0f)
            {
                Direccion = h > 0f ? 1 : -1;
                if (sr != null) sr.flipX = Direccion < 0;   // asume que el sprite mira a la derecha
            }

            ActualizarVisualSalto();
        }

        void FixedUpdate()
        {
            Vector2 v = LeerVelocidad();
            v.x = entradaH * velocidad;

            bool enSuelo = EstaEnSuelo();
            bool recienSalto = (Time.time - tiempoUltimoSalto) < 0.15f;

            // Solo reinicia los saltos si está en el suelo, no acaba de saltar y no está subiendo
            if (enSuelo && !recienSalto && v.y <= 0.01f)
            {
                saltosUsados = 0;
                hizoDobleSalto = false;
                estaSaltandoVisual = false;
            }

            if (solicitarSalto)
            {
                solicitarSalto = false;

                // Primer salto requiere estar en el suelo; segundo salto se puede dar en el aire
                if (saltosUsados < maxSaltos && (saltosUsados > 0 || enSuelo))
                {
                    saltosUsados++;
                    tiempoUltimoSalto = Time.time;
                    estaSaltandoVisual = true;
                    v.y = fuerzaSalto;

                    if (saltosUsados >= 2)
                    {
                        hizoDobleSalto = true;
                    }
                }
            }

            // Descenso lento solo después del segundo salto, mientras cae y mantiene presionada la tecla
            if (hizoDobleSalto && teclaSaltoMantenida && v.y < 0f)
            {
                if (v.y < velocidadCaidaLenta)
                {
                    v.y = velocidadCaidaLenta;
                }
            }

            EscribirVelocidad(v);
        }

        void ActualizarVisualSalto()
        {
            bool mostrarPoseSalto = estaSaltandoVisual && !EstaEscondido;

            if (sr != null)
            {
                if (mostrarPoseSalto && spriteSalto != null)
                {
                    if (sr.sprite != spriteSalto) sr.sprite = spriteSalto;
                }
                else if (spriteNormal != null && sr.sprite != spriteNormal)
                {
                    sr.sprite = spriteNormal;
                }
            }

            if (usarParametroAnimatorSaltando && anim != null)
            {
                anim.SetBool("Saltando", mostrarPoseSalto);
            }
        }

        bool EstaEnSuelo()
        {
            Vector2 origen = puntoSuelo != null
                ? (Vector2)puntoSuelo.position
                : (Vector2)transform.position + Vector2.down * 0.45f;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origen, radioSuelo, capaSuelo);
            foreach (Collider2D hit in hits)
            {
                if (hit == null || hit.isTrigger) continue;
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                return true;
            }

            return false;
        }

        // ---------- Interacción ----------
        void Interactuar()
        {
            if (EstaEscondido && escondite != null)
            {
                escondite.Interactuar(this);   // salir del escondite
                return;
            }

            Interactable mejor = null;
            float mejorDist = float.MaxValue;

            foreach (Collider2D col in Physics2D.OverlapCircleAll(transform.position, radioInteraccion))
            {
                Interactable inter = col.GetComponentInParent<Interactable>();
                if (inter == null) continue;

                float d = Vector2.Distance(transform.position, col.transform.position);
                if (d < mejorDist) { mejorDist = d; mejor = inter; }
            }

            if (mejor != null) mejor.Interactuar(this);
        }

        public void AlternarEsconder(HideSpot spot)
        {
            EstaEscondido = !EstaEscondido;
            escondite = EstaEscondido ? spot : null;

            if (EstaEscondido)
            {
                transform.position = new Vector3(spot.transform.position.x, transform.position.y, transform.position.z);
                EscribirVelocidad(Vector2.zero);
                hizoDobleSalto = false;
                saltosUsados = 0;
                estaSaltandoVisual = false;
            }

            if (sr != null)
            {
                Color c = sr.color;
                c.a = EstaEscondido ? 0.4f : 1f;
                sr.color = c;
            }

            ActualizarVisualSalto();
        }

        public void Teletransportar(Vector2 destino)
        {
            transform.position = new Vector3(destino.x, destino.y, transform.position.z);
            EscribirVelocidad(Vector2.zero);
            hizoDobleSalto = false;
            saltosUsados = 0;
            estaSaltandoVisual = false;
            ActualizarVisualSalto();
        }

        // ---------- Ítems (teclas 1, 2, 3) ----------
        void PulsarSlot(int slot)
        {
            ItemData item = GestorInventario.Obtener(slot);
            if (item == null) return;

            GestorInventario.Seleccionar(slot);
            if (GestorInventario.PanelAbierto) return;   // con el inventario abierto solo se consultan detalles

            bool usado = false;
            switch (item.tipo)
            {
                case ItemType.Pan: usado = LanzarPan(); break;
                case ItemType.Pluma: usado = HacerCosquillas(); break;
                case ItemType.Sombrero: usado = PonerSombrero(); break;
                default: GameManager.Aviso(item.descripcion); break;
            }

            if (usado && item.consumible) GestorInventario.QuitarItem(item);
        }

        bool LanzarPan()
        {
            Vector2 destino = (Vector2)transform.position + Vector2.right * Direccion * distanciaPan;
            NoiseSystem.Emit(destino, radioRuidoPan, true);

            if (prefabPan != null)
            {
                GameObject pan = Instantiate(prefabPan, destino, Quaternion.identity);
                Destroy(pan, 5f);
            }
            GameManager.Aviso("Lanzaste el pan.");
            return true;
        }

        bool HacerCosquillas()
        {
            foreach (Collider2D col in Physics2D.OverlapCircleAll(transform.position, radioPluma))
            {
                HunterAI cazador = col.GetComponentInParent<HunterAI>();
                if (cazador != null && cazador.Distraer(segundosCosquillas))
                {
                    GameManager.Aviso("¡Cosquillas!");
                    return true;
                }
            }
            GameManager.Aviso("No hay nadie al alcance de la pluma.");
            return false;
        }

        bool PonerSombrero()
        {
            if (Camuflado) return false;
            StartCoroutine(RutinaCamuflaje());
            return true;
        }

        IEnumerator RutinaCamuflaje()
        {
            Camuflado = true;
            GameManager.Aviso("Te pusiste el sombrero: camuflaje activo.");
            yield return new WaitForSeconds(segundosCamuflaje);
            Camuflado = false;
        }

        // ---------- Compatibilidad Unity 6 (linearVelocity) y anteriores (velocity) ----------
        Vector2 LeerVelocidad()
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }

        void EscribirVelocidad(Vector2 v)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }
    }
}