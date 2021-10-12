define(["app", "js/MaintainCompletionStatusListprocess/MaintainCompletionStatusListprocessView", "js/MaintainCompletionStatusListprocess/MaintainCompletionStatusListprocessModel", "jquery"], function (app, MaintainCompletionStatusListprocessView, MaintainData, $) {

    var $$ = Dom7;

    //定义点击按钮
    var bindings = [{
        //更新Update按钮
        element: '.MaintainData-save-link',
        event: 'click',
        handler: saveMaintainData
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
        console.log("---------已完成维护单处理--------");
        console.log("接收传值主键id:" + query.id);
        console.log("用户名id:" + app.user.id);

        var MaintainData = GetID_SelectMaintainData(query.id);

        var GetPartsInfo = GetPartsInfoList();

        var GetSBTypeList = GetSBType();
        //console.log(MaintainData);

        MaintainCompletionStatusListprocessView.render({
            model: JSON.parse(MaintainData),//
            userId: app.user.id,
            bindings: bindings,//调用点击事件
            GetPartsInfoList: JSON.parse(GetPartsInfo),//配件信息
            GetSBTypeList: JSON.parse(GetSBTypeList),//配件信息设备下的设备种类
        });

    }

    //根据id获取维护单
    function GetID_SelectMaintainData(id) {
        console.log("进入-获取已完成单任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetID_SelectMaintainData?id=' + id;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("数据:" + JSON.parse(data)["thisContact"]);
                //页面初始化加载数据	
                setTimeout(() => {
                    if (JSON.parse(data)["thisContact"] == "") {
                        $("#ThisContact").html(`
							<option value="">-请选择-</option>
							<option value=老板>老板</option>
							<option value=车队>车队</option>
							<option value=司机>司机</option>
						`).val('');
                    } else if (JSON.parse(data)["thisContact"] == "老板") {
                        $("#ThisContact").html(`
							<option value="">-请选择-</option>
							<option value=老板>老板</option>
							<option value=车队>车队</option>
							<option value=司机>司机</option>
						`).val('老板');
                    } else if (JSON.parse(data)["thisContact"] == "车队") {
                        $("#ThisContact").html(`
							<option value="">-请选择-</option>
							<option value=老板>老板</option>
							<option value=车队>车队</option>
							<option value=司机>司机</option>
						`).val('车队');
                    } else if (JSON.parse(data)["thisContact"] == "司机") {
                        $("#ThisContact").html(`
							<option value="">-请选择-</option>
							<option value=老板>老板</option>
							<option value=车队>车队</option>
							<option value=司机>司机</option>
						`).val('司机');
                    }

                    //是人为破坏加载
                    $(":radio[name='YNArtificialDestruction'][value='" + JSON.parse(data)["ynArtificialDestruction"] + "']").prop("checked", "checked");
                    var t1 = document.getElementById('t1');
                    if (JSON.parse(data)["ynArtificialDestruction"] == "是") {
                        t1.style.display = '';
                    } else {
                        t1.style.display = 'none';
                    }

                    //是否更换配件
                    $(":radio[name='YNReplacementParts'][value='" + JSON.parse(data)["ynReplacementParts"] + "']").prop("checked", "checked");
                    var s1 = document.getElementById('s1');
                    var myid = document.getElementById('myid');
                    var myid1 = document.getElementById('myid1');
                    if (JSON.parse(data)["ynReplacementParts"] == "是") {
                        s1.style.display = '';

                        //配件信息
                        var partsInfo = JSON.parse(data)["partsInfo"];
                        var partsInfo_ = partsInfo.split(',');
                        for (k in partsInfo_) {
                            console.log("切割：" + partsInfo_[k]);
                            //选中
                            if (partsInfo_[k] == "正反转") {
                                $("#PositiveAndNegative").prop("checked", true);
                            }
                            if (partsInfo_[k] == "设备") {
                                $("#Equipment").prop("checked", true);
                                //选中设备
                                $("#myid").show();

                                //设备种类
                                var SBZL = JSON.parse(data)["sbType"];
                                $("#SBType option[value='" + SBZL + "']").prop("selected", true);
                                console.log("设备种类:" + SBZL);

                                //设备类型
                                console.log("设备类型:" + JSON.parse(data)["sblx"]);
                                if (JSON.parse(data)["sblx"] == "新") {
                                    $("#SBLX").html(`
										<option value="新">新</option>
										<option value="旧">旧 </option>
									`).val('新');
                                } else {
                                    $("#SBLX").html(`
										<option value="新">新</option>
										<option value="旧">旧 </option>
									`).val('旧');
                                }
                            }
                            if (partsInfo_[k] == "Sim卡") {
                                $("#SIMCard").prop("checked", true);
                                //选中Sim卡
                                $("#myid1").show();
                            }
                            if (partsInfo_[k] == "油针") {
                                $("#OilNeedle").prop("checked", true);
                            }
                        }
                    } else {
                        myid.style.display = 'none';
                        myid1.style.display = 'none';
                    }

                }, 100)

                GetValue = data;
            }
        });
        return GetValue;
    }


    //修改提交Edit
    function saveMaintainData(inputValues) {
        console.log("进入修改事件...");

        var thisDriverTel = $("#thisDriverTel").val();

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

        //取到form表单的数据
        console.log("取到表单数据:" + $("#MaintainCompletionDataForm").serialize());

        var ajaxUrl = app.postUrl + 'AppMaintainData/UpdataMaintaindataList';
        console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            data: $("#MaintainCompletionDataForm").serialize(),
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
                    app.f7.dialog.alert("修改成功!");//提示框
                } else {
                    app.f7.dialog.alert("修改失败!");//提示框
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
                //console.log(data);
                GetShebiType = data;
            }
        });
        return GetShebiType;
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
        console.log("车牌" + id);
        //获取选中的value
        var ddr = $("#ThisContact").find("option:selected").val();
        console.log("本次联系人" + ddr);

        if (ddr == "") {
            //app.f7.dialog.alert("请选择本次联系人");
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