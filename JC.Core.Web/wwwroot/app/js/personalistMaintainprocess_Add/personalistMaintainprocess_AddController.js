define(["app", "js/personalistMaintainprocess_Add/personalistMaintainprocess_AddView", "js/personalistMaintainprocess/personalistMaintainprocessModel", "jquery"], function (app, personalistMaintainprocess_AddView, MaintainData, $) {

    var $$ = Dom7;

    //定义点击按钮
    var bindings = [{
        //添加Add按钮
        element: '.MaintainData-Add-link',
        event: 'click',
        handler: AddMaintainData
    },
    //是否认为破坏按钮
    {
        element: '.YNArtificialDestructionBtn',
        event: 'click',
        handler: GetYNArtificialDestruction
    },
    //是否更换配件
    {
        element: '.YNReplacementPartsBtn',
        event: 'click',
        handler: GetYNReplacementParts
    },
    //设备
    {
        element: '.Equipment',
        event: 'click',
        handler: GetShebei
    },
    //Sim
    {
        element: '.SIMCard',
        event: 'click',
        handler: GetSim
    },
    //本次联系人点击事件
    {
        element: '.ThisContactBtn',
        event: 'click',
        handler: GetThisTelBtn
    },
    ];

    //初始化
    function init(query) {
        console.log("用户名id:" + app.user.id);

        var GetPartsInfo = GetPartsInfoList();

        var GetSBTypeList = GetSBType();

        var GetThisDriver = GetThisTelBtn();
		
		var GetWHRegionList = GetWHRegion();

        personalistMaintainprocess_AddView.render({
            userId: app.user.id,
            bindings: bindings,//调用点击事件 
            GetPartsInfoList: JSON.parse(GetPartsInfo),//配件信息
            GetSBTypeList: JSON.parse(GetSBTypeList),//配件信息设备下的设备种类
			GetWHRegionList:JSON.parse(GetWHRegionList),//获取维护区域
        });

    }


    //新增提交Add
    function AddMaintainData(inputValues) {
        console.log("进入添加事件Add...");

        //先验证此车是否在维护表中已经存在
        var Carnum = $("#CarNum").val();
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetCarCheck?Carnum=' + Carnum;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            error: function (xhr, status) {
                app.f7.alert(status);
            },
            success: function (data, status, xhr) {
                //console.log(JSON.parse(data));
                //判断此维护单是否已经存在，避免重复添加
                if (JSON.parse(data) == "此车辆已经存在维护单！") {
                    app.f7.dialog.alert("此车辆已经存在维护单！");
                } else {
                    //进行文本的校验
                    var thisDriverTel = $("#thisDriverTel").val();
                    if (thisDriverTel == "" || thisDriverTel == null) {
                        app.f7.dialog.alert("联系人电话不可为空。");
                        $("#thisDriverTel").focus();
                    } else {
                        //选中的checkbox
                        var obj = document.getElementsByName("PartsInfoValue");
                        var check_val = [];
                        for (k in obj) {
                            if (obj[k].checked) {
                                check_val.push(obj[k].value);
                            }
                        }
                        //将选中的checkbox赋值给隐藏标签
                        $("#PartsInfo").val(check_val);
                        console.log("值:" + $("#PartsInfo").val());

                        console.log("取到Add表单数据:" + $("#MaintainDataForm").serialize());
                        //F7跨域调用接口写法
                        var ajaxUrl = app.postUrl + 'AppMaintainData/AddMaintaindataList';
                        app.f7.request({
                            url: ajaxUrl,
                            data: $("#MaintainDataForm").serialize(),
                            method: "Post",
                            async: false,//必须要同步，而不是异步
                            error: function (xhr, status) {
                                app.f7.alert(status);
                            },
                            success: function (data, status, xhr) {
                                console.log(data);
                                //var jsonobj=JSON.parse(data);
                                //app.f7.alert(jsonobj.message);
                                if (data > 0) {
                                    app.f7.dialog.alert("新增成功!");//提示框
                                } else if (data == "false") {
                                    app.f7.dialog.alert("该车辆暂无异常数据!");
                                } else {
                                    app.f7.dialog.alert("新增失败!");//提示框
                                }
                               
                              

                            }
                        });
                    }
                    console.log(thisDriverTel);

                }
            }
        });
    }

    //加载配件信息
    function GetPartsInfoList() {
        console.log("获取配件信息");
        var GetInfo = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetPartsInfo';

        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log(data);
                GetInfo = data;
            }
        });
        return GetInfo;
    }

    //加载配件信息下设备的-设备种类
    function GetSBType() {
        console.log("设备种类");
        var GetShebiType = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetSBType';
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log(data);
                GetShebiType = data;
            }
        });
        return GetShebiType;
    }
	
	//维护区域数据加载
	function GetWHRegion() {
	    console.log("获取维护区域");
	    var GetInfo = "";
	    var ajaxUrl = app.postUrl + 'AppMaintainData/GetWHRegion';
	
	    app.f7.request({
	        url: ajaxUrl,
	        method: "Post",
	        async: false,//必须要同步，而不是异步
	        success: function (data, status, xhr) {
	            console.log("维护区域:" + JSON.parse(data));
	            GetInfo = data;
	        }
	    });
	    return GetInfo;
	}


    //页面js存放处_____________________________________________________

    //是否人为破坏按钮事件
    function GetYNArtificialDestruction() {
        console.log("是否人为破坏按钮事件");
        var t1 = document.getElementById('t1');
        var aFruit = document.getElementsByName("YNArtificialDestruction");

        var check_val = [];
        for (k in aFruit) {
            if (aFruit[k].checked)
                //console.log(aFruit[k].value);
                if (aFruit[k].value == "是") {
                    //app.f7.dialog.alert(aFruit[k].value);
                    t1.style.display = '';
                } else {
                    //app.f7.dialog.alert(aFruit[k].value);
                    t1.style.display = 'none';
                }
        }

    }

    //是否更换配件
    function GetYNReplacementParts() {
        console.log("是否更换配件按钮事件");
        var s1 = document.getElementById('s1');
        var myid = document.getElementById('myid');
        var myid1 = document.getElementById('myid1');

        var aFruit = document.getElementsByName("YNReplacementParts");
        var check_val = [];
        for (k in aFruit) {
            if (aFruit[k].checked)
                //console.log(aFruit[k].value);
                if (aFruit[k].value == "是") {
                    //app.f7.dialog.alert(aFruit[k].value);
                    s1.style.display = '';
                } else {
                    //app.f7.dialog.alert(aFruit[k].value);
                    s1.style.display = 'none';
                    myid.style.display = 'none';
                    myid1.style.display = 'none';
                }
        }
    }

    //设备按钮事件
    function GetShebei() {
        console.log("选择设备按钮事件");
        var isChecked = $('#Equipment').prop('checked');//是否选中
        console.log(isChecked);
        if (isChecked == true) {
            $("#myid").show();
        } else {
            $("#myid").hide();
        }
    }

    //Sim按钮事件
    function GetSim() {
        console.log("选择Sim按钮事件");
        var isChecked = $('#SIMCard').prop('checked');//是否选中
        console.log(isChecked);
        if (isChecked == true) {
            $("#myid1").show();
        } else {
            $("#myid1").hide();
        }
    }

    //本次联系人点击事件
    function GetThisTelBtn() {
        console.log("本次联系人点击事件");
        //车牌
        var id = $("#CarNum").val();
        //获取选中的value
        var ddr = $("#ThisContact").find("option:selected").val();
        var str = $("#ThisContact").find("option:selected").text();
        console.log("选中的文本:" + str);
        if (ddr == "" || str == "-请选择-") {
            //app.f7.dialog.alert("请选择本次联系人");
            $("#thisDriverTel").val("");
            return false;
        }
        if (ddr == "老板" || ddr == "车队" || ddr == "司机") {
            console.log("获取本次联系人电话");
            //定义变量存放拼接IP
            var ajaxUrl = app.postUrl + 'AppMaintainData/GetTelNumber?id=' + id + '&value=' + ddr;

            app.f7.request({
                url: ajaxUrl,
                method: "Post",
                async: false,//必须要同步，而不是异步
                success: function (data, status, xhr) {
                    console.log(data);
                    if (data != "null") {
                        //给文本赋值
                        $("#thisDriverTel").val(data.replace("\"", "").replace("\"", ""));
                    } else {
                        //app.f7.dialog.alert("本次联系人无电话号码！请输入。");
                        $("#thisDriverTel").val("");
                    }

                }
            });
        }
    }

    //将数据返回
    return {
        init: init
    };
});