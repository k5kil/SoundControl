# Sound Control

تطبيق ويندوز 11 صغير للتحكم السريع بالصوت:
- اختيار السماعة والمايك الافتراضيين
- التحكم بمستوى الصوت ومستوى المايك
- كتم المايك
- ثيم داكن وفاتح

## المتطلبات
- Windows 10/11
- .NET 9 Desktop Runtime

## التشغيل
شغّل `SoundControl.exe` من صفحة Releases.

## البناء من المصدر
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true

## المكتبات
- NAudio
