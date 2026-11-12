# Space Defense Station (Meta XR)

Joc de defensa en Realitat Virtual i Mixta desenvolupat amb el Meta XR SDK per a Meta Quest.

L'objectiu és defensar una estació orbital equipada amb 4 torretes situades als quatre punts cardinals. Els enemics ataquen des de diferents direccions, obligant-te a moure't per la instal·lació, gestionar l'escalfament de les armes i protegir la salut de la base durant 4 onades consecutives.

---

## Com es juga

- **Mou-te per la nau**: Fes servir el teletransport per moure't ràpidament d'una torreta a una altra segons per on ataquin els robots.
- **Controla les torretes**: Agafa el joystick de cada taula amb la mà virtual per orientar el canó i prem el gallet per obrir foc.
- **Controla la calor**: Si dispares massa seguit, el canó es bloquejarà per sobreescalfament i hauràs d'esperar uns segons que es refredi.
- **Inicia les onades**: Prem el botó físic 3D de la taula de control per arrencar cada ronda.
- **Victòria o Derrota**: Si elimines els atacants de les 4 onades, salves la base i guanyes. Si els robots arriben a la instal·lació i et deixen sense vida, la partida s'acaba. Pots reiniciar pitjant el botó de qualsevol taula.

---

## Building Blocks de Meta XR integrats

- **Passthrough (Realitat Mixta)**: Integra l'estació espacial amb el teu entorn real.
- **Locomotion (Teleportation)**: Desplaçament suau i còmode amb raig per evitar qualsevol sensació de mareig.
- **Poke Interaction**: Botons 3D a les taules que pots prémer directament amb el dit.
- **Grab Interaction**: Agafada natural per controlar la palanca de punteria de la torreta.
- **Haptics**: Vibració tàctil als comandaments Touch en disparar per notar el retrocés de cada tret.
- **Text-to-Speech (TTS Agent)**: Un narrador per veu que t'alerta en temps real quan comença un atac o quan la torreta s'està escalfant massa.

---

## So i Interfície

- **Àudio dinàmic**: Música de fons, trets espacialitzats a la posició de cada canó, alarma d'onades, teletransport i passes procedurals que sonen al teu ritme quan camines.
- **Pantalles hologràfiques**: Cada torreta té la seva pantalla amb la ronda actual, els enemics vius, la temperatura de l'arma i la vida de la base. Durant el combat el vidre es manté net per no tapar-te la visió dels enemics.

---

## Requisits

- Unity 2022.3 LTS o superior.
- Meta Quest 2, 3 o Pro (Standalone Android o Quest Link).
- Meta XR Core SDK i Meta XR Interaction SDK (OpenXR).