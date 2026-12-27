// What vvvv sees of this assembly: the namespace VL.IO.GamePad as category IO.GamePad.
// Platform helpers go to IO.GamePad.Advanced (ImportAsIs covers only its own namespace, hence ImportType).
[assembly: ImportAsIs(Namespace = "VL.IO.GamePad", Category = "IO.GamePad")]
[assembly: ImportType(typeof(VL.IO.GamePad.Advanced.PlatformInfo), Category = "IO.GamePad.Advanced")]
[assembly: ImportType(typeof(VL.IO.GamePad.Advanced.SteamOsDetect), Category = "IO.GamePad.Advanced")]
[assembly: ImportType(typeof(VL.IO.GamePad.Advanced.PlatformMode), Category = "IO.GamePad.Advanced")]
