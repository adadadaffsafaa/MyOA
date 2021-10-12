// 初始化 app
var myApp = new Framework7();

// 为便于使用，自定义DOM库名字为$$
var $$ = Dom7;

// 添加视图
var mainView = myApp.addView('.view-main', {
  // 让这个视图支持动态导航栏
  dynamicNavbar: true
});




// 添加车辆弹出层
$$('.confirm-ok').on('click', function () {
    myApp.confirm('您目前添加的车辆只有一辆，是否进行新增?', function () {
       
    });
});

