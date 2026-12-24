from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
OUT=Path(__file__).resolve().parent
OUT.mkdir(parents=True,exist_ok=True)
REG=r'C:\Windows\Fonts\arial.ttf'; BOLD=r'C:\Windows\Fonts\arialbd.ttf'
def font(size,b=False): return ImageFont.truetype(BOLD if b else REG,size)
def base(w,h,title):
 im=Image.new('RGB',(w,h),'white'); d=ImageDraw.Draw(im); d.text((w//2,32),title,font=font(30,True),fill='#16324f',anchor='ma'); return im,d
def box(d,xy,text,fill='#f4f8fc',outline='#24527a',rad=18,size=22):
 d.rounded_rectangle(xy,radius=rad,fill=fill,outline=outline,width=3); x1,y1,x2,y2=xy
 lines=text.split('\n'); heights=[d.textbbox((0,0),x,font=font(size))[3] for x in lines]; total=sum(heights)+8*(len(lines)-1); y=(y1+y2-total)//2
 for line,hh in zip(lines,heights): d.text(((x1+x2)//2,y),line,font=font(size),fill='#14212b',anchor='ma'); y+=hh+8
def arrow(d,a,b,label=None):
 d.line([a,b],fill='#24445d',width=3); import math
 ang=math.atan2(b[1]-a[1],b[0]-a[0]); n=15
 p1=(b[0]-n*math.cos(ang-0.45),b[1]-n*math.sin(ang-0.45)); p2=(b[0]-n*math.cos(ang+0.45),b[1]-n*math.sin(ang+0.45)); d.polygon([b,p1,p2],fill='#24445d')
 if label: d.text(((a[0]+b[0])//2,(a[1]+b[1])//2-24),label,font=font(17),fill='#334e68',anchor='mm')
def save(im,n): im.save(OUT/n,dpi=(180,180))

# Варианты использования
im,d=base(1700,920,'Диаграмма вариантов использования')
d.rounded_rectangle((300,110,1360,850),radius=18,outline='#244e70',width=4)
d.text((830,130),'Web-сайт авиакомпании',font=font(25,True),fill='#16324f',anchor='ma')
# Участники системы
for x,y,label in [(130,315,'Посетитель'),(1540,610,'Клиент')]:
 d.ellipse((x-20,y-95,x+20,y-55),outline='#182b3a',width=4); d.line((x,y-55,x,y+35),fill='#182b3a',width=4); d.line((x-45,y-15,x+45,y-15),fill='#182b3a',width=4); d.line((x,y+35,x-38,y+85),fill='#182b3a',width=4); d.line((x,y+35,x+38,y+85),fill='#182b3a',width=4); d.text((x,y+105),label,font=font(20,True),fill='#14212b',anchor='ma')
cases=[(590,260,'Просмотр расписания'),(590,420,'Поиск рейса'),(590,580,'Регистрация / вход'),(1070,220,'Просмотр счёта'),(1070,370,'Изменение профиля'),(1070,520,'Бронирование'),(1070,670,'Просмотр своих броней'),(1070,800,'Отмена своей брони')]
for x,y,t in cases: d.ellipse((x-190,y-42,x+190,y+42),fill='#f7fbff',outline='#24527a',width=3); d.text((x,y),t,font=font(20),fill='#14212b',anchor='mm')
for y in [260,420,580]: arrow(d,(180,y),(400,y))
for y in [220,370,520,670,800]: arrow(d,(1490,610),(1260,y))
save(im,'use_cases.png')

# Диаграмма последовательности
im,d=base(1700,900,'Последовательность создания брони')
xs=[160,480,810,1140,1480]; labels=['Клиент','Razor View','BookingsController','AirlineDbContext','SQL Server']
for x,l in zip(xs,labels): box(d,(x-115,105,x+115,165),l,size=18); d.line((x,165,x,820),fill='#9aa9b5',width=2)
msgs=[(0,1,'Ввести параметры рейса'),(1,2,'POST /Bookings/Create + token'),(2,3,'Проверить рейсы и клиента'),(3,4,'Выбрать рейсы, остаток, очки'),(4,3,'Данные рейса и занятости'),(3,2,'Модель и результат проверки'),(2,3,'Создать Booking + BookingLeg'),(3,4,'SaveChanges в транзакции'),(4,3,'Подтверждение записи'),(3,2,'Commit'),(2,1,'Redirect к деталям'),(1,0,'Показать номер, сумму и статус')]
y=225
for a,b,t in msgs:
 # Ответ направлен влево
 if b<a: arrow(d,(xs[a],y),(xs[b],y),t)
 else: arrow(d,(xs[a],y),(xs[b],y),t)
 y+=48
save(im,'sequence_booking.png')

# Алгоритм оформления брони
im,d=base(1250,1500,'Алгоритм оформления заявки')
box(d,(360,100,890,180),'Начало: POST с данными брони',size=22)
box(d,(360,235,890,315),'Проверить вход, поля, класс и даты',size=21); arrow(d,(625,180),(625,235))
box(d,(360,370,890,450),'Загрузить клиента и рейсы',size=21); arrow(d,(625,315),(625,370))
d.polygon([(625,500),(870,590),(625,680),(380,590)],fill='#fff9e8',outline='#a87500'); d.text((625,590),'Дата совпала?\nРейсы существуют?',font=font(21,True),fill='#14212b',anchor='mm'); arrow(d,(625,450),(625,500))
box(d,(50,555,300,640),'Показать ошибку',fill='#fff1f0',outline='#a33',size=19); arrow(d,(380,590),(300,590),'Нет')
box(d,(430,735,820,815),'Начать транзакцию',size=21); arrow(d,(625,680),(625,735),'Да')
box(d,(350,880,900,960),'Посчитать остаток мест\nпо рейсу, дате и классу',size=21); arrow(d,(625,815),(625,880))
d.polygon([(625,1010),(870,1095),(625,1180),(380,1095)],fill='#fff9e8',outline='#a87500'); d.text((625,1095),'Мест и очков\nдостаточно?',font=font(21,True),fill='#14212b',anchor='mm'); arrow(d,(625,960),(625,1010))
box(d,(50,1060,300,1140),'Откатить\nпоказать ошибку',fill='#fff1f0',outline='#a33',size=19); arrow(d,(380,1095),(300,1095),'Нет')
box(d,(430,1250,820,1330),'Рассчитать тариф, сохранить\nзаявку и сегменты, Commit',size=21); arrow(d,(625,1180),(625,1250),'Да')
box(d,(430,1380,820,1450),'Показать детали брони'); arrow(d,(625,1330),(625,1380))
save(im,'booking_flow.png')

# Алгоритм расчёта тарифа
im,d=base(1400,1250,'Алгоритм расчёта тарифа и очков')
box(d,(430,100,970,180),'Получить класс, сегменты, места, флаги очков',size=21)
d.polygon([(700,250),(950,340),(700,430),(450,340)],fill='#fff9e8',outline='#a87500'); d.text((700,340),'Выбран бесплатный\nперелёт?',font=font(21,True),fill='#14212b',anchor='mm'); arrow(d,(700,180),(700,250))
box(d,(45,480,490,590),'Стоимость 0 ₽; требуется\n1000 очков × места × сегменты',size=20); arrow(d,(450,340),(300,480),'Да')
d.polygon([(700,520),(950,610),(700,700),(450,610)],fill='#fff9e8',outline='#a87500'); d.text((700,610),'Выбрано повышение\nдо VIP?',font=font(21,True),fill='#14212b',anchor='mm'); arrow(d,(700,430),(700,520),'Нет')
box(d,(45,780,490,890),'VIP-места по экономическому тарифу;\nтребуется 500 очков × места × сегменты',size=18); arrow(d,(450,610),(300,780),'Да')
box(d,(910,780,1355,890),'Обычный выбранный класс\nи его тариф',size=20); arrow(d,(950,610),(1130,780),'Нет')
box(d,(470,1010,930,1090),'Проверить баланс очков и остаток мест',size=20)
d.line([(260,590),(260,970),(470,1040)],fill='#24445d',width=3); arrow(d,(490,890),(545,1010))
arrow(d,(1130,890),(900,1010))
box(d,(470,1150,930,1225),'При успехе списать очки и сохранить итог',size=20); arrow(d,(700,1090),(700,1150))
save(im,'fare_flow.png')

# Модель базы данных
im,d=base(1650,1300,'ER-модель базы данных')
entities={
 'Customers':(80,230,510,750,['PK Id','FullName','Email (UNIQUE)','PasswordHash','Role','RewardPoints','AnnualAirKilometers']),
 'Bookings':(620,230,1060,750,['PK Id','FK CustomerId','CreatedUtc','RoundTrip','ServiceClass','SeatCount','RewardRedemption','RewardUpgrade','TotalPrice','Status']),
 'BookingLegs':(1180,230,1580,700,['PK Id','FK BookingId','FK FlightId','TravelDate']),
 'Flights':(1180,780,1580,1240,['PK Id','Number','Origin','Destination','DepartureUtc','ArrivalUtc','Economy/VipCapacity','Economy/VipFare','Status'])}
for name,(x1,y1,x2,y2,fields) in entities.items():
 d.rounded_rectangle((x1,y1,x2,y2),radius=12,fill='#f8fbff',outline='#24527a',width=4); d.rectangle((x1,y1,x2,y1+55),fill='#dceaf5',outline='#24527a',width=2); d.text(((x1+x2)//2,y1+28),name,font=font(22,True),fill='#16324f',anchor='mm')
 y=y1+72
 for f in fields: d.text((x1+20,y),f,font=font(18),fill='#14212b'); y+=38
arrow(d,(510,430),(620,430),'1 : N')
arrow(d,(1060,450),(1180,450),'1 : N')
arrow(d,(1380,700),(1380,780),'N : 1')
save(im,'er_model.png')
