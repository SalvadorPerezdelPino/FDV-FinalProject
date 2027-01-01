# Proyecto final de Fundamentos del Desarrollo de Videojuegos
## Introducción
En este proyecto de fin de asignatura se ha preparado un prototipo de juego en 2D desarrollado en Unity. La idea principal de este juego trata sobre un personaje que debe correr sobre el césped para posteriormente saltar e intentar alcanzar la mayor distancia posible. El juego se divide en dos partes: la carrera inicial junto con el salto y la caída. Durante la caída, el jugador deberá recoger las monedas, evitar los enemigos y trampas e intentar alcanzar las plataformas de rebote, que permiten volver a subir cierta altura para lograr una mayor distancia final.

La entrada del portfolio correspondiente con el vídeo explicativo se puede encontrar en [este enlace]().

## Elementos incluidos
A continuación se muestran los detalles técnicos principales del juego.

### Scrolling infinito
La base del juego es saltar a lo largo de un vasto campo. Para ello, el jugador se mueve dentro del mundo y este reutiliza tanto el fondo como el suelo para lograr una sensación de infinitud.

### Parallax
El fondo está dividido en diferentes capas que se mueven a diferente velocidad entre sí y que se repiten en bucle alrededor del jugador. Aplicando esta diferencia de velocidades, conseguimos un efecto de parallax, dando una sensación de profundidad al mapa en 2D.

### Cinemachine
Para obtener la vista de dónde se encuentra el jugador, se ha utilizado el módulo de Cinemachine. En este apartado se han utilizado dos targets distintos. Uno de ellos es el jugador mientras está corriendo y elevándose tras saltar. El otro es un punto de referencia que realiza la misma trayectoria de caída. De esta manera, durante la caída no se pierde la forma de la trayectoria y el jugador puede moverse libremente dentro de los límites de la cámara.

Por otro lado, se ha aprovechado este tipo de cámara para realizar el efecto de agitar cuando se pierde una vida mediante la aplicación de un CinemachineImpulse.

### Movimiento mediante físicas
Como es un juego del estilo plataformas, donde se plantea un elemento físico como es el tiro parabólico del personaje, se ha empleado físicas para mover al personaje. Para el movimiento como tal, se ha modificado su velocidad lineal. Para el salto, se aplica un impulso. En el mismo salto se decide si lo ha hecho cerca del borde (bien) o lejos del borde (regular). En función de cuánto de bien haya salido el salto, se ajusta el efecto de la gravedad para conseguir un salto más o menos acentuado.

### Pooling de elementos en pantalla
En este tipo de juego, los elementos que aparecen en pantalla se suelen repetir y con una cantidad limitada. Por eso, se ha aplicado un sistema de pooling que reutiliza los objetos que ya no se muestren en pantalla. Para ello, se han colocado unos colliders en los bordes para detectar que el objeto ha salido por completo. En el momento que se active el trigger asociado, el elemento vuelve a su pool correspondiente. En el juego existe un pool para cada tipo diferente de objeto que puede aparecer: monedas, trampolines, enemigos y pinchos.

### Colisiones y Triggers
Al trabajar con físicas y pooling, los colliders abundan en el proyecto. En el caso del suelo y la rampa, se han colocado un BoxCollider2D y un PolygonCollider2D que sostienen al jugador mientras está corriendo. Durante la caída, cada objeto que aparece en la pantalla tiene un collider ajustado como trigger, de manera que realiza su acción correspondiente. Por ejemplo, si el jugador alcanza una moneda, esta desaparece y se suma al contador. Sin embargo, si el jugador toca a un enemigo, este le hará perder una vida. Todas estas interacciones se gestionan con el evento OnTriggerEnter2D.

### UI
Para mostrar la información durante la partida se ha diseñado un HUD que recoge la distancia recorrida, vida actual y monedas obtenidas. Mientras se está jugando, también se puede acceder a un menú de pausa al pulsar el escape. En este menú se muestran pequeñas opciones como continuar o salir del juego y los ajustes de sonido. Dentro de los ajustes de sonido se han colocado unos slider para poder gestionar el volumen de los grupos correspondientes.

### Animaciones
El personaje principal maneja sus animaciones a través de una máquina de estado. Los estados posibles son: descanso, caminando, corriendo, saltando o cayendo. Entre el descanso, caminar y correr, la variable fundamental es la velocidad de movimiento. Estando en cualquier estado se puede transicionar al estado de salto, el cual pasa al estado de caída con un parámetro booleano. Esto se hace para que no sea inmediata la caída y pueda repetirse la animación de salto varias veces al rebotar en los trampolines.

Existen otras animaciones, como la de perder vida. En este caso, dicha animación se activa una única vez en el momento del golpe. Otras animaciones se reproducen en bucle, como las flechas de dirección, las monedas a recoger o los enemigos que vuelan.

### Sonido y AudioMixer
En este proyecto se gestionan tres grupos de sonido: la música, los efectos y el grupo que engloba los dos anteriores. De esta manera, desde la pantalla de ajustes, se puede nivelar el volumen de cada grupo individualmente para que el usuario pueda tener una mejor experiencia. Cada efecto tiene un clip asignado que se reproduce en el gestor del audio del juego, mediante la escucha de diferentes eventos que invoca el personaje principal.

### Eventos personalizados
El personaje principal tiene asociado diferentes eventos para que otros sistemas puedan recibir la señal sin necesidad de que este personaje tenga una referencia directa a dichos sistemas. Los eventos están relacionados con el salto, perder vidas, tocar el suelo, etc.

## Assets
Assets creados por mí en Aseprite: 
- Vidas con animación
- Monedas con animación
- Flechas laterales que indican movimiento libre con animación
- Rampa de salto
- Bola de pinchos

Assets de la comunidad:
- Personaje: https://ozzbit-games.itch.io/fantasy-character
- Fondos: https://gandalfhardcore.itch.io/free-pixel-art-sidescroller-asset-pack-32x32-overworld
- Nubes: https://kekaiyo.itch.io/clouds
- Suelo: https://shackhal.itch.io/multi-platformer-tileset
- Murciélago: https://papoycore.itch.io/bat
- UI: https://kenney.nl/assets/ui-pack-pixel-adventure
- Sonidos obtenidos en Freesound y Kenney; y música en OpenGameArt