require.config({
    paths: {
        handlebars: "lib/handlebars-v4.7.3",
        text: "lib/text",
        hbs: "lib/hbs",
        jquery: "lib/jquery-1.8.3.min",
    },
    shim: {
        handlebars: {
            exports: "Handlebars"
        },
    }
});

define('app', ['lib/router', 'js/utils', 'routes'], function (Router, Utils, Routes) {
    Router.init();
    var $$ = Dom7;
    var postUrl = 'https://oa.egongli.net/';
    //var postUrl = 'http://192.168.10.69:5001/';
    var user = {
        id: '',
        openid: '',
        name: '',
        orgCode: '',
        orgId: '',
        orgName: '',
        isLogin: false
    }
    var f7 = new Framework7({
        //只取苹果样式
        theme: 'ios',
        // App root element
        root: '#app',
        // App Name
        name: '佳创办公',
        // App id
        id: 'com.myapp.test',
        //自动启用深色模式
        autoDarkTheme: true,
        // Enable swipe panel
        panel: {
            swipe: 'left',
        },
        modalTitle: "系统提示",
        modalButtonOk: "确定",
        modalButtonCancel: "取消",
        modalPreloaderTitle: "加载中...",
        modalUsernamePlaceholder: "用户名",
        modalPasswordPlaceholder: "密码",
        // Add default routes
        routes: Routes.routes,

    });
    //console.log(Routes.routes);
    var mainView = f7.views.create('.view-main');
    var userId = null;
    //判断是否登陆
    /*var userId = localStorage.getItem("userId");//从缓存中取出值
    var userName = localStorage.getItem("userName");//从缓存中取出用户名*/

    //根据键值获取cookie值
    var userId = getCookie('userId');
    var userName = getCookie('userName');

    console.log("判断是否登陆：" + userId);
    if (userId != null) {

        f7.loginScreen.close();
        //获取当前登录用户信息
        user.id = userId;
        user.name = userName;

        console.log("当前登录用户id:" + userId);
        console.log("当前登录用户：" + userName);

    }





    //绑定登陆事件
    $$(".loginbtn").on('click', login);
    //清空
    $$("#LoginName").on("click", function () {
        $$(".iname").html("");
    });

    $$("#LoginName").on("blur", function () {
        if ($$("#LoginName").val() == "") {
            $$(".iname").html("用户名");
        }
    });

    $$("#Password").on("click", function () {
        $$(".ipwd").html("");
    });

    $$("#Password").on("blur", function () {
        if ($$("#LoginName").val() == "") {
            $$(".ipwd").html("密码");
        }
    });

    console.log(user.isLogin);
    if (!user.isLogin) {

        f7.loginScreen.open();
    } else {
        f7.loginScreen.close();

    }

    //用户登陆
    function login() {
        console.log("用户登陆");
        //f7.dialog.alert('登陆失败');
        if ($$("#LoginName").val() == "") {
            f7.dialog.alert('请输入登陆账号');
            return;
        }
        if ($$("#Password").val() == "") {
            f7.dialog.alert('请输入登陆密码');
            return;
        }
        f7.request.post(postUrl + 'AppUser/Login', { LoginName: $$("#LoginName").val(), Password: $$("#Password").val(), Code: $$("#Code").val()}, function (data) {
            if (data.flag) {
                user.id = data.data.id;
                user.name = data.data.realName;

                /*   localStorage.setItem("userId", user.id);//加入缓存
                   localStorage.setItem("userName", user.name);//加入缓存*/

                //创建cookie，保存用户ID和用户名
                setCookie('userId', user.id, 365);
                setCookie('userName', user.name, 365);

                console.log("登录id:" + user.id);
                console.log("登录用户:" + user.name);

                f7.dialog.alert("当前登录用户为：" + user.name);

                f7.loginScreen.close();
            } else {
                f7.dialog.alert(data.msg);
                console.log(data.msg);
                return;
            }
        }, 'json');
    }

    //设置cookie
    function setCookie(c_name, value, expiredays) {
        var exdate = new Date()
        exdate.setDate(exdate.getDate() + expiredays)
        document.cookie = c_name + "=" + escape(value) +
            ((expiredays == null) ? "" : ";expires=" + exdate.toGMTString())
    }

    //获取cookie
    function getCookie(c_name) {
        if (document.cookie.length > 0) {
            c_start = document.cookie.indexOf(c_name + "=")
            if (c_start != -1) {
                c_start = c_start + c_name.length + 1
                c_end = document.cookie.indexOf(";", c_start)
                if (c_end == -1) c_end = document.cookie.length
                return unescape(document.cookie.substring(c_start, c_end))
            }
        }
        return null;
    }

    return {
        f7: f7,
        mainView: mainView,
        router: Router,
        utils: Utils,
        user: user,
        postUrl: postUrl,//将全局变量IP地址返回
    };
});

