# FenrisTask
Visualize golf club movement based on JSON data

Content and setup:
The GolfClubScene in the Scene folder contains the finished task.
In that scene the GolfClubMover should have the GolfClubMover.cs Script already attached.
The Script is assigned the data from the Ressources folder, which contains the data points and critical events.

Usage:
When all of the above is the case and Play is pressed, the console should say "GolfClubMover is ready to go!"
If there is a problem with the scripts initialization it will say so in the console as well.
The slider is used to move the golf club. The colored points mark the data points.

Assumptions:
The golf club does not deform significantly so the Start, Mid and Shaft should always be approximately in one line.
The JSON data format does not change. The script only works if the same data format is used as the one that was used for the task.
It is ok to show the data points as well. If they bother the user they could be turned invisible by disabling the mesh renderers.
I chose to implement the slider, so I didn't add an autoplay function.

Implementation:
Reading the JSON Data was not easy because the data points are missing an identifier. This means that a special JSON parser needed to be coded for this task.
I have hard coded that only data points between P1 and P7 are considered for the movement of the golf club, as requested.
There is a total of two scripts. DataPoint.cs only contains the definition of how a data point looks like. The other script GolfClubMover.cs contains the JSON parser as well as the full functionality to make the golf club move correctly.
