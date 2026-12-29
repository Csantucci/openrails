.. _weather-extension:

*****************
Weather Extension
*****************

**<ORNYMG only>**

.. note::

    The Weather Extension is **not** present in the standard ORNYMG pack.
    It is present only in the **OR_NewYear_MG_WE** pack, and it is not
    present in the official Open Rails version.

.. index::
   single: Weather Extension
   single: Weather Editor

Introduction
============

The *Weather Extension* (WE) is an addition to Open Rails NewYear MG (ORNYMG)
that gives much finer control over how the sky, the clouds, the fog and the
precipitation look. It was created by ExRail and is distributed as a separate
build of ORNYMG, called *Open Rails NYMG Weather Extension* (the main menu
shows this name at its bottom left), contained in the OR_NewYear_MG_WE pack.
The standard ORNYMG pack does not contain it.

The extension adds:

- six weather types in addition to the standard *Clear*, *Rain* and *Snow*:
  *Few*, *PartlyCloudy*, *Cloudy*, *Foggy*, *SnowStorm* and *Desert*;
- a separate set of parameters for every combination of weather type and
  season (9 weather types x 4 seasons = 36 sets);
- separate values for sunrise, noon and sunset, which are blended smoothly
  as the simulated time of day changes;
- sky dome pictures for sunrise, noon and sunset and three cloud layers for
  every weather type;
- two independent precipitation systems, each with its own wind;
- colour, brightness and contrast correction of vegetation and terrain;
- an in-game *Weather Editor* to change all of these values while
  watching the result, and to save them.

Discussion, testing reports and new versions can be found in the Elvas Tower
forum, in the topic *New version of ORNYMG Weather Extension*.

Apart from what is described in this chapter, the Weather Extension behaves
like standard ORNYMG. In particular it does not change any of the standard
key assignments or the standard mouse behaviour.

Selecting the Weather
=====================

Weather types
-------------

The Weather Extension knows nine weather types. The number in the first
column is the value used in the ``Weather ( )`` parameter of an activity
file:

.. csv-table::
   :header: "Value", "Weather type", "Precipitation", "Description"
   :widths: 8, 18, 18, 56

   "0", "Clear", "none", "Clear sky"
   "1", "Snow", "snow", "Snowfall"
   "2", "Rain", "rain", "Rainfall"
   "3", "Few", "none", "A few clouds"
   "4", "Cloudy", "none", "Cloudy sky"
   "5", "Desert", "none", "Desert sky"
   "6", "SnowStorm", "heavy snow", "Snowstorm"
   "7", "Foggy", "none", "Fog"
   "8", "PartlyCloudy", "none", "Partly cloudy sky"

Values 3 to 8 are understood only by the Weather Extension. MSTS and the
other Open Rails versions know only values 0 to 2.

Where the weather is chosen
---------------------------

- In *Explore Route* mode and in *Timetable* mode, the weather is chosen in
  the main menu, where all nine weather types are listed.
- In *Activity* mode the weather comes from the ``Weather ( )`` parameter
  of the activity file, as in standard Open Rails.
- If the experimental option *Activity weather randomization* is active,
  the initial weather and its changes are randomized as in standard Open
  Rails. Randomization only produces *Clear*, *Rain* and *Snow*.

Changing the weather type while driving
---------------------------------------

The key *Debug Weather Change* (``<Alt+P>`` by default) changes the weather
type. In the Weather Extension it steps through all nine types in this
order:

*Clear*, *Rain*, *Snow*, *SnowStorm*, *Foggy*, *Desert*, *Few*, *Cloudy*,
*PartlyCloudy*, and then *Clear* again.

At each step the parameters and the textures of the new weather type are
loaded for the current season. A manual weather change stops any running
activity weather change or randomization, as in standard Open Rails.

The standard runtime weather keys (overcast, fog, precipitation intensity
and precipitation liquidity) work as in standard ORNYMG. When the
precipitation intensity is reduced to zero, the Weather Extension keeps the
current weather type instead of switching to *Clear*.

How the Weather Is Built
========================

Parameter sets
--------------

For each weather type and each season the Weather Extension stores one set
of parameters in a *weather file* (see :ref:`weather-extension-files`). When
a session starts, or when the weather type changes, the file matching the
current season and weather type is loaded. If the file does not exist, it
is created with built-in default values.

Most parameters have three values: one for **sunrise**, one for **noon**
and one for **sunset**. They are blended according to the simulated time:

- between sunrise and noon (12:00) the value moves gradually from the
  *sunrise* value to the *noon* value;
- between noon and sunset it moves gradually from the *noon* value to the
  *sunset* value;
- before sunrise the *sunrise* value is used, after sunset the *sunset*
  value is used.

The sunrise and sunset times come from the environment (``.env``) file of
the route for the current season and weather. The blended value is shown in
the *Current* (or *Color Mix*) column of the Weather Editor.

The fog colour is also darkened at night and when the sky is overcast, so
that the fog does not glow in the dark.

Sky and clouds
--------------

For each weather type the sky is drawn with three sky dome pictures
(sunrise, noon and sunset), blended in the same way as the parameters, and
with three cloud layers. The opacity of each cloud layer is set by the
*Overcast* values 1, 2 and 3. Overcast 1 is also the overall overcast of
standard Open Rails: it is changed by the standard *Debug Overcast* keys and
it affects the scene lighting and the estimated wind force.

The clouds move with the *Wind - Speed & Direction* values of the Weather
Editor.

Precipitation
-------------

Rain and snow are drawn by two independent precipitation systems. Each one
has its own wind vector (*Precipitation 1 Wind* and *Precipitation 2
Wind*), so that, for example, a near layer of drops can fall at a
different angle from a distant one. The amount of precipitation and the
proportion of rain and snow (*liquidity*) are controlled as in standard
Open Rails.

Vegetation and terrain
----------------------

The colours of vegetation and of terrain can be corrected separately with
three values each:

- *Desaturation* – lower values give greyer, less saturated colours;
- *Brightness*;
- *Contrast*.

A value of 1.00 leaves the colours unchanged.

.. _weather-extension-editor:

The Weather Editor
==================

Opening the editor
------------------

Press ``<F3>`` while driving to open or close the *Weather Editor*
window. The window title shows the editor version.

The top of the window shows the simulated time, the sunrise and sunset
times read from the route, the simulation time, the weather type and the
season.

.. figure:: images/weather-extension-editor.png
   :align: center
   :width: 545px

   The Weather Editor, with the blue value of *Sky Fog Color Sunrise*
   selected

On a client of a multiplayer session the values cannot be changed:
clients always use the weather of the server.

Changing a value
----------------

1. Click the value you want to change. The value and the name of its row
   turn orange. Clicking the name of a row selects the first value of
   that row.
2. Press ``<Ctrl+Plus(Numpad)>`` to increase the selected value, or
   ``<Ctrl+Minus(Numpad)>`` to decrease it. Hold the key down to keep
   changing it.

The effect is visible immediately in the 3D view. The *Current* and
*Color Mix* columns cannot be selected: they show the blended value
currently in use.

.. note::

   Colour values range from 0 to 255. Increasing 255 gives 0 and
   decreasing 0 gives 255, so watch the value while holding the key.

Editor rows
-----------

.. csv-table::
   :header: "Row", "Columns", "Step", "Meaning"
   :widths: 25, 25, 10, 40

   "Wind - Speed & Direction", "speed, direction", "0.10, 0.01", "Speed and direction of the cloud movement"
   "Sun Size", "sunrise, noon, sunset", "0.025", "Size of the sun disc"
   "Sky View Distance", "sunrise, noon, sunset", "10 m", "Distance at which the sky fog is complete"
   "Scenery View Distance", "sunrise, noon, sunset", "10 m", "Distance at which the scenery fog is complete (visibility)"
   "Sky Fog Color Sunrise / Noon / Sunset", "red, green, blue", "1", "Colour of the fog on the sky"
   "Scenery Fog Color Sunrise / Noon / Sunset", "red, green, blue", "1", "Colour of the fog on the scenery"
   "Overcasts - Clouds Opacity", "layer 1, 2, 3", "0.01", "Opacity of the three cloud layers"
   "Precipitation 1 Wind", "X, Y, Z", "0.10", "Wind vector of the first precipitation system"
   "Precipitation 2 Wind", "X, Y, Z", "0.10", "Wind vector of the second precipitation system"
   "Precipitation Particle Size", "size", "0.02", "Size of rain drops and snow flakes"
   "Precipitation Liquidity & Intensity", "liquidity, intensity", "–", "Display only: use the standard precipitation keys"
   "Vegetation", "desaturation, brightness, contrast", "0.02", "Colour correction of vegetation"
   "Scenery", "desaturation, brightness, contrast", "0.02", "Colour correction of terrain"

Reloading textures and saving
-----------------------------

The two buttons at the bottom of the window are:

- *Reload Texture* – reloads the sky dome and cloud pictures of the current
  weather type, and the weather file of the current weather type and
  season. Use it after editing a picture with an image editor: the new
  picture is shown without restarting Open Rails. Because the weather file
  is reloaded too, save your changes first, or they are lost.
- *Save Weather* – writes all current values to the weather file of the
  current weather type and season. The same can be done with the key
  ``<Alt+Shift+Backspace>``. The values are also written to the Open Rails
  log.

Changes that are not saved are lost when the session ends or when the
weather type changes.

.. _weather-extension-files:

Files
=====

Weather files
-------------

The parameter sets are stored in the folder
``Program\Content\Weather\Saves``, one file per weather type and season::

   WeatherType_<Season><Type>.bin

where ``<Season>`` is ``Spring``, ``Summer``, ``Autumn`` or ``Winter`` and
``<Type>`` is one of the weather type names listed above, for example
``WeatherType_SummerCloudy.bin`` or ``WeatherType_WinterSnowStorm.bin``.

- To share your settings, copy these files.
- To return to the built-in defaults of one weather type and season,
  delete its file: it is created again with the default values the next
  time that weather is loaded.

Pictures
--------

The pictures are in the folder ``Program\Content\Weather``. For each weather
type ``<Type>`` there are:

.. csv-table::
   :header: "File", "Use"
   :widths: 45, 55

   "<Type>_SkyDome_Sunrise.png", "Sky dome at sunrise"
   "<Type>_SkyDome_Noon.png", "Sky dome at noon"
   "<Type>_SkyDome_Sunset.png", "Sky dome at sunset"
   "<Type>_Clouds1.png", "Cloud layer 1 (opacity: Overcast 1)"
   "<Type>_Clouds2.png", "Cloud layer 2 (opacity: Overcast 2)"
   "<Type>_Clouds3.png", "Cloud layer 3 (opacity: Overcast 3)"

The same pictures are used in all seasons. Further pictures are
``Raindrop.png``, ``Raindrop1.png`` to ``Raindrop10.png``, ``Snowflake.png``
and ``Sun.png``.

A picture can be replaced by another one with the same name and the same
format. Click *Reload Texture* in the Weather Editor to see the result.

Sounds
------

Each weather type plays its own sound, with one ``.sms`` file for inside
views and one for outside views. The files are searched first in the
``SOUND`` folder of the route and then in the ``SOUND`` folder of the MSTS
installation:

.. csv-table::
   :header: "Weather type", "Inside", "Outside"
   :widths: 30, 35, 35

   "Clear", "clear_in.sms", "clear_ex.sms"
   "Rain", "rain_in.sms", "rain_ex.sms"
   "Snow", "snow_in.sms", "snow_ex.sms"
   "Few", "few_in.sms", "few_ex.sms"
   "Cloudy", "cloudy_in.sms", "cloudy_ex.sms"
   "Desert", "desert_in.sms", "desert_ex.sms"
   "SnowStorm", "SnowStorm_in.sms", "SnowStorm_ex.sms"
   "Foggy", "Foggy_in.sms", "Foggy_ex.sms"
   "PartlyCloudy", "PartlyCloudy_in.sms", "PartlyCloudy_ex.sms"

The wind sounds ``wind_in.sms`` and ``wind_ex.sms`` of standard ORNYMG are
played in addition. The volume of the rain, snow and snowstorm sounds
follows the precipitation intensity.

Options
=======

The *ORNYMG Only* tab of the Options window contains the settings of the
precipitation box and of the wind (*Wind variability*, *Max Wind speed*).
They work as in standard ORNYMG (see the *Options* chapter of the Open Rails
manual); the precipitation box set there is the box of precipitation
system 1. In the Weather Extension its default size is 90 m high, 700 m
wide and 700 m long.

The second precipitation system has its own box, and both systems have a
maximum number of particles. These settings are not shown in the Options
window; they can only be changed in the stored settings (registry or
``OpenRails.ini``):

.. csv-table::
   :header: "Setting", "Default", "Meaning"
   :widths: 35, 15, 50

   "NumberOfParticles", "60000", "Maximum particles of precipitation system 1"
   "PrecipitationBoxHeight2", "90", "Height (m) of the box of precipitation system 2"
   "PrecipitationBoxWidth2", "400", "Width (m) of the box of precipitation system 2"
   "PrecipitationBoxLength2", "400", "Length (m) of the box of precipitation system 2"
   "NumberOfParticles2", "100000", "Maximum particles of precipitation system 2"

Large boxes and many particles need a powerful graphics card.

Key Assignments
===============

The Weather Extension adds these commands. They use keys that are not used
by standard Open Rails, and they can be changed in the *Keyboard* tab of
the Options window like any other command.

.. csv-table::
   :header: "Command", "Default key", "Action"
   :widths: 35, 25, 40

   "Display Weather Window", "<F3>", "Open or close the Weather Editor"
   "Weather Editor Increase Value", "<Ctrl+Plus(Numpad)>", "Increase the selected value"
   "Weather Editor Decrease Value", "<Ctrl+Minus(Numpad)>", "Decrease the selected value"
   "DebugWeatherSave", "<Alt+Shift+Backspace>", "Save the current weather (same as *Save Weather*)"

The standard command *Debug Weather Change* (``<Alt+P>``) cycles through all
nine weather types, as described above.

Information for Developers
==========================

Source files
------------

.. csv-table::
   :header: "File", "Content"
   :widths: 55, 45

   "Orts.Formats.Msts/ActivityFile.cs", "``WeatherType`` enumeration with the nine weather types"
   "Orts.Simulation/Simulation/Weather.cs", "``WeatherExtension``: all weather parameters (sunrise, noon, sunset and blended values)"
   "RunActivity/Viewer3D/Weather.cs", "``WeatherControl``: loading, defaults and saving of the weather files, weather sounds, weather type cycle, Weather Editor key handling (``GuiSelection``)"
   "RunActivity/Viewer3D/Popups/WeatherWindow.cs", "``WeatherEditorWindow``: layout of the editor and selection of the value to change"
   "RunActivity/Viewer3D/Sky.cs", "Sky dome and cloud textures of each weather type"
   "RunActivity/Viewer3D/Materials.cs", "``WeatherFloatMix`` and ``WeatherColorMix`` (sunrise/noon/sunset blending), ``FogDay2Night``, passing the values to the shaders"
   "RunActivity/Viewer3D/Precipitation.cs", "The two precipitation systems"
   "RunActivity/Viewer3D/Shaders.cs", "Shader parameters added by the extension"
   "RunActivity/Content/SkyShader.fx", "Sky dome blending, three cloud layers, cloud movement, sun size"
   "RunActivity/Content/SceneryShader.fx, SceneryShaderLight.fx", "Vegetation and terrain desaturation, brightness and contrast (``ContrastSaturationBrightness``)"
   "RunActivity/Content/PrecipitationShader.fx", "Particle size"
   "Orts.Common/Input/UserCommand.cs, Orts.Settings/InputSettings.cs", "Weather Extension commands and their default keys"
   "Menu/MainForm.cs", "List of weather types in the main menu"

Weather file format
-------------------

A weather file is written with .NET ``BinaryWriter``: ``int`` is 4 bytes,
``float`` is a 4-byte single, ``bool`` and ``byte`` are 1 byte, all
little-endian. Files shorter than 64 bytes are treated as missing. The
fields are, in order:

.. csv-table::
   :header: "Type", "Field"
   :widths: 25, 75

   "int", "Weather control type (always 0)"
   "bool", "Randomized weather"
   "bool", "Weather change on"
   "float", "Precipitation liquidity"
   "float", "Precipitation intensity (particles per second per m²)"
   "float x 2", "Wind speed, wind direction (sky)"
   "float x 3", "Precipitation 1 wind X, Y, Z"
   "float x 3", "Precipitation 2 wind X, Y, Z"
   "float x 2", "Particle size 1, particle size 2"
   "float x 3", "Overcast 1, 2, 3"
   "float x 3", "Sun size sunrise, noon, sunset"
   "float x 3", "Sky fog distance sunrise, noon, sunset"
   "byte x 9", "Sky fog colour sunrise R, G, B; noon R, G, B; sunset R, G, B"
   "float x 3", "Scenery fog distance sunrise, noon, sunset"
   "byte x 9", "Scenery fog colour sunrise R, G, B; noon R, G, B; sunset R, G, B"
   "float x 3", "Vegetation desaturation, brightness, contrast"
   "float x 3", "Terrain desaturation, brightness, contrast"

The default values written when a file is missing are in
``WeatherControl.SetInitialWeatherParameters``.

Adding a weather type
---------------------

A new weather type cannot be added without changing the source code. The
following places must be updated:

- the ``WeatherType`` enumeration in ``ActivityFile.cs``;
- the list of weather types in ``Menu/MainForm.cs``;
- ``SetInitialWeatherParameters``, ``UpdateWeatherParameters``,
  ``UpdateSoundSources``, the *Debug Weather Change* cycle in ``Update``
  and the weather type names in ``GuiUpdateStats`` and ``GuiSelection``
  (``RunActivity/Viewer3D/Weather.cs``), together with a new sound list;
- the texture selection in ``Sky.cs``;
- new pictures in ``Content/Weather`` and new ``.sms`` files.

Building this documentation
---------------------------

This chapter is part of the Open Rails manual in
``Source\Documentation\Manual`` and is written in reStructuredText for
Sphinx. Besides being included in the full manual, it is configured in
``conf.py`` as a separate LaTeX document, so that a PDF of this chapter
alone can be produced. With Python, Sphinx, the ``sphinx_rtd_theme``
package and a LaTeX distribution (for example MiKTeX) installed, run in
``Source\Documentation\Manual``::

   make.bat latexpdf

The PDF of this chapter is ``_build\latex\WeatherExtension.pdf``; the full
manual is ``_build\latex\Manual.pdf``.

**</ORNYMG only>**
