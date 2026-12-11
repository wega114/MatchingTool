from pywinauto.application import Application
import warnings
import time
import os
import pywinauto
import pyautogui as pag

warnings.filterwarnings('ignore')

app = Application(backend="uia").connect(title_re="Qualcomm Radio Control Tool")
app_dlg = app.Dialog

###Step 4 : Push FTM Mode ###
app_dlg.window(auto_id="imageControl", found_index=0).click_input(button='left')
app_dlg.window(title="QRCT").click_input(button='left')
screenWidth, screenHeight = pag.size()  #獲取螢幕的尺寸
if screenWidth == 1366 and screenHeight ==768 :
    pywinauto.mouse.click(button='left', coords=(390, 547))
elif screenWidth == 1920 and screenHeight ==1080 :
    pywinauto.mouse.click(button='left', coords=(375, 755))
app_dlg.window(class_name = "Address Band Root").type_keys('{SPACE}')
app_dlg.window(class_name = "Address Band Root").type_keys('D:\AutoRF\Project\Merlot\cfg\QRCT')
app_dlg.window(class_name = "Address Band Root").type_keys('{ENTER}')
app_dlg.window(class_name = "Edit").type_keys('QRCT_log.txt')
app_dlg.window(title="存檔(S)").click_input(button='left')