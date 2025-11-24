function handleLogin(e) {
    e.preventDefault();
    const email = document.getElementById('email').value.trim();
    const password = document.getElementById('password').value.trim();


    // مثال: تحقق بسيط على côté client قبل الإرسال
    if (!email || !password) {
        alert('من فضلك ادخل البريد وكلمة المرور');
        return false;
    }


    // في تطبيق حقيقي ترسل بيانات إلى السيرفر باستخدام fetch/axios
    // هنا نوجه المستخدم لصفحة رئيسية وهمية (يمكنكم تعديل المسار)
    window.location.href = '/Home/Index';
    return false;
}